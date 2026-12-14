namespace MathBox.Models;

/// <summary>En ruta i svaret, till exempel "Input interpretation" eller "Solutions". Wolfram kallar dem pods.</summary>
/// <param name="Id">Wolframs eget id, till exempel "Result" eller "Solution".</param>
/// <param name="Title">Rubriken som Wolfram ger rutan.</param>
/// <param name="Texts">Texten i rutans delar (subpods). Kan vara tom om rutan bara har en bild.</param>
public sealed record Pod(string Id, string Title, IReadOnlyList<string> Texts);

/// <summary>Det tolkade svaret på en fråga.</summary>
public sealed record WolframResult(IReadOnlyList<Pod> Pods);
