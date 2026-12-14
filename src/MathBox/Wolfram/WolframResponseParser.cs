using System.Text.Json;
using MathBox.Models;

namespace MathBox.Wolfram;

/// <summary>
/// Gör om Wolframs JSON-svar till ett <see cref="WolframResult"/>.
/// STARTVERSION (slice 1): den här klarar bara det lyckade svaret. Alla andra former av svar ger
/// i dag en tom lista eller en krasch. Gör den robust, ett test i taget. Se UPPGIFT.md.
/// </summary>
public static class WolframResponseParser
{
    public static WolframResult Parse(int statusCode, string body)
    {
        using JsonDocument doc = JsonDocument.Parse(body);
        JsonElement queryResult = doc.RootElement.GetProperty("queryresult");

        var pods = new List<Pod>();
        if (queryResult.TryGetProperty("pods", out JsonElement podArray))
        {
            foreach (JsonElement pod in podArray.EnumerateArray())
            {
                var texts = new List<string>();
                foreach (JsonElement subpod in pod.GetProperty("subpods").EnumerateArray())
                {
                    texts.Add(subpod.GetProperty("plaintext").GetString() ?? "");
                }

                pods.Add(new Pod(pod.GetProperty("id").GetString() ?? "", pod.GetProperty("title").GetString() ?? "", texts));
            }
        }

        return new WolframResult(pods);
    }
}
