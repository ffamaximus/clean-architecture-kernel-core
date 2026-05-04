using System.Diagnostics;

namespace CleanArchitecture.Kernel.Application.Mediator;

public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        CancellationToken cancellationToken,
        Func<Task<TResponse>> next)
    {
        var sw = Stopwatch.StartNew();

        var response = await next();

        sw.Stop();
        Console.WriteLine($"{typeof(TRequest).Name} executed in {sw.ElapsedMilliseconds}ms");

        return response;
    }
}
