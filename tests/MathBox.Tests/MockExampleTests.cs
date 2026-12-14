using MathBox.Models;
using MathBox.Wolfram;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace MathBox.Tests;

/// <summary>
/// Så här ser en mock ut. Det här är ETT EXEMPEL på syntaxen, och det testar ingen kod av er.
/// Era riktiga tester ska skapa en mock av IWolframClient och skicka in den i er egen klass (slice 2).
/// </summary>
public class MockExampleTests
{
    [Fact]
    public async Task Mock_CanReturnAnAnswer()
    {
        var client = Substitute.For<IWolframClient>();
        client.QueryAsync("2+2", Arg.Any<CancellationToken>())
              .Returns(new WolframResult([new Pod("Result", "Result", ["4"])]));

        WolframResult result = await client.QueryAsync("2+2");

        Assert.Equal("4", result.Pods[0].Texts[0]);
        await client.Received(1).QueryAsync("2+2", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Mock_CanThrowAnError()
    {
        var client = Substitute.For<IWolframClient>();
        client.QueryAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
              .ThrowsAsync(new WolframException("Fel nyckel."));

        await Assert.ThrowsAsync<WolframException>(() => client.QueryAsync("2+2"));
    }
}
