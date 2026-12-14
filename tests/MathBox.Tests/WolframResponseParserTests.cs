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
        Pod resultPod = result.Pods.Single(p => p.Id == "Result");
        Assert.Equal(6, result.Pods.Count);
        Assert.Equal(["x = ±2"], resultPod.Texts);
    }

    // SLICE 1: skriv ett test per svarsform (se UPPGIFT.md), se dem bli röda, och rätta WolframResponseParser.
}
