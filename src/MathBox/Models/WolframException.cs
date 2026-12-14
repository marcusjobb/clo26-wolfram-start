namespace MathBox.Models;

/// <summary>
/// Ett tydligt fel från Wolfram|Alpha (eller på vägen dit). Appen visar meddelandet för användaren
/// i stället för att krascha eller skriva ut en tom rad.
/// </summary>
public sealed class WolframException : Exception
{
    public WolframException(string message, int? statusCode = null, Exception? inner = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
    }

    /// <summary>HTTP-statuskoden, om felet kom från ett svar.</summary>
    public int? StatusCode { get; }
}
