using MathBox.Models;

namespace MathBox.Wolfram;

/// <summary>
/// En låtsasklient som alltid svarar likadant, utan nätverk och utan nyckel. Använd den för att köra appen
/// innan ni har en nyckel. I era tester ska ni hellre skapa en mock med NSubstitute, så att ni själva bestämmer
/// vad som händer i varje test.
/// </summary>
public sealed class FakeWolframClient : IWolframClient
{
    public Task<WolframResult> QueryAsync(string input, CancellationToken cancellationToken = default)
    {
        var result = new WolframResult(
        [
            new Pod("Input", "Input interpretation", [input]),
            new Pod("Result", "Result", ["42 (ett låtsassvar från FakeWolframClient)"]),
        ]);
        return Task.FromResult(result);
    }
}
