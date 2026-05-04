namespace CleanArchitecture.Kernel.Application.Mediator.Behaviors;

public class ExceptionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        CancellationToken cancellationToken,
        Func<Task<TResponse>> next)
    {
        try
        {
            return await next();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unhandled exception for {typeof(TRequest).Name}: {ex.Message}");
            throw;
        }
    }
}
