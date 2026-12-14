using MathBox.Models;
using MathBox.Wolfram;

namespace MathBox.Tests;

public class WolframResponseParserTests
{
    [Fact]
    public void Parse_SuccessfulAnswer_ReturnsPodsWithText()
    {
        // Arrange
        string body = TestFiles.Read("wolfram_ok.json");

        // Act
        WolframResult result = WolframResponseParser.Parse(200, body);

        // Assert
        Assert.Equal(2, result.Pods.Count);
        Assert.Equal("Solutions", result.Pods[1].Title);
        Assert.Equal(["x = -2", "x = 2"], result.Pods[1].Texts);
    }

    // SLICE 1: skriv ett test per svarsform (se UPPGIFT.md), se dem bli röda, och rätta WolframResponseParser.
}
