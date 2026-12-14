using MathBox.Models;

namespace MathBox.Wolfram;

/// <summary>
/// Det enda som resten av appen känner till om Wolfram|Alpha. Bakom interfacet kan det vara det riktiga anropet
/// eller en mock i ett test. Era tester ska alltid använda en mock.
/// </summary>
public interface IWolframClient
{
    /// <summary>Ställer en fråga och ger tillbaka det tolkade svaret. Kastar <see cref="WolframException"/> om något går fel.</summary>
    Task<WolframResult> QueryAsync(string input, CancellationToken cancellationToken = default);
}
