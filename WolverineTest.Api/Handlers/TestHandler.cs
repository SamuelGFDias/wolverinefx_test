using FastExpressionCompiler;
using Wolverine;

namespace WolverineTest.Api.Handlers;

public record TestCommand(string Message);

public class TestContext
{
    public int Level { get; set; } = 0;
    public string LogSteps { get; set; } = "Início";
}

public static class TestHandler
{
    public static HandlerContinuation Validate(TestCommand request, TestContext context)
    {
        context.Level = 1;
        context.LogSteps += " -> Validate";

        var @continue = !string.IsNullOrWhiteSpace(request.Message)
            ? HandlerContinuation.Continue
            : HandlerContinuation.Stop;

        context.LogSteps += $" -> {@continue}";
        
        return @continue;
    }

    public static void Before(TestContext context)
    {
        Console.WriteLine($"[Before] Level recebido: {context.Level}");

        context.Level = 2;
        context.LogSteps += " -> Before";
    }

    public static void Handle(TestCommand request, TestContext context)
    {
        Console.WriteLine($"[Handle] Mensagem: {request.Message}");
        Console.WriteLine($"[Handle] Level recebido: {context.Level}");

        context.Level = 3;
        context.LogSteps += " -> Handle";
    }

    public static void After(TestContext context)
    {
        Console.WriteLine($"[After] Level recebido: {context.Level}");
        context.Level = 4;
        context.LogSteps += " -> After";
    }

    public static void Finally(TestContext context)
    {
        context.LogSteps += " -> Finally";
        Console.WriteLine($"[Finally] Fluxo completo: {context.LogSteps}");
    }
}