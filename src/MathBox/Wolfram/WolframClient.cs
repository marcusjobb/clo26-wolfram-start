using MathBox.Models;

namespace MathBox.Wolfram;

/// <summary>
/// Pratar med Wolfram|Alpha (Full Results API). ANROPET är färdigt: den här klassen bygger adressen (https) och skickar den.
/// Att TOLKA svaret är er uppgift (slice 1): se <see cref="WolframResponseParser"/>.
/// </summary>
public sealed class WolframClient : IWolframClient
{
    private const string Endpoint = "https://api.wolframalpha.com/v2/query";

    private readonly HttpClient _http;
    private readonly string _appId;

    public WolframClient(HttpClient http, string appId)
    {
        _http = http;
        _appId = appId;
    }

    public async Task<WolframResult> QueryAsync(string input, CancellationToken cancellationToken = default)
    {
        // Uri.EscapeDataString gör att "x^2 + 1 = 5" blir en giltig adress. Nyckeln skickas med, men skrivs aldrig ut.
        string url = $"{Endpoint}?appid={Uri.EscapeDataString(_appId)}&input={Uri.EscapeDataString(input)}&output=json&format=plaintext";

        try
        {
            using HttpResponseMessage response = await _http.GetAsync(url, cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);

            // Från och med här är det ert ansvar att tolka svaret rätt, oavsett statuskod.
            return WolframResponseParser.Parse((int)response.StatusCode, body);
        }
        catch (HttpRequestException ex)
        {
            throw new WolframException("Kunde inte nå Wolfram|Alpha. Kontrollera nätverket och försök igen.", inner: ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            // HttpClient kastar TaskCanceledException när tiden tar slut, inte bara när någon avbryter.
            throw new WolframException("Wolfram|Alpha svarade inte i tid. Försök igen.", inner: ex);
        }
    }
}
