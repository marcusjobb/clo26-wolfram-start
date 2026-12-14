using MathBox.Models;
using MathBox.Wolfram;
using Microsoft.Extensions.Configuration;

// Nyckeln (AppID) läses ur user-secrets eller en miljövariabel. Den får ALDRIG stå i koden, i repot eller i zippen.
IConfiguration config = new ConfigurationBuilder()
    .AddUserSecrets<WolframClient>()
    .AddEnvironmentVariables()
    .Build();

IWolframClient client = CreateClient(config);

Console.WriteLine("MathBox: ställ en matematisk fråga, till exempel 'solve x^2 - 4 = 0'. Skriv 'sluta' för att avsluta.");
while (true)
{
    Console.Write("Fråga: ");
    string? input = Console.ReadLine();
    if (input is null || input.Trim().Equals("sluta", StringComparison.OrdinalIgnoreCase)) break;
    if (string.IsNullOrWhiteSpace(input)) continue;

    try
    {
        WolframResult result = await client.QueryAsync(input);

        // STARTVERSION (slice 3): skriver bara ut allt rakt av. Gör presentationen vettig, i en egen klass med tester.
        foreach (Pod pod in result.Pods)
        {
            Console.WriteLine($"{pod.Title}: {string.Join(" | ", pod.Texts)}");
        }
    }
    catch (WolframException ex)
    {
        // Ett fel från Wolfram ska bli ett meddelande, inte en krasch.
        Console.WriteLine($"Något gick fel: {ex.Message}");
    }
}

static IWolframClient CreateClient(IConfiguration config)
{
    // WOLFRAM_PROVIDER: fake (standard, ingen nyckel behövs) eller wolfram.
    string provider = (config["WOLFRAM_PROVIDER"] ?? "fake").ToLowerInvariant();
    if (provider != "wolfram") return new FakeWolframClient();

    string? appId = config["WOLFRAM_APP_ID"];
    if (string.IsNullOrWhiteSpace(appId))
    {
        Console.WriteLine("Nyckeln WOLFRAM_APP_ID saknas. Se README.md, avsnittet 'Nyckeln'.");
        Environment.Exit(1);
    }

    return new WolframClient(new HttpClient { Timeout = TimeSpan.FromSeconds(30) }, appId);
}
