namespace CleanArchitecture.Kernel.Application.Mediator;

public enum PublishStrategy
{
    Sequential,
    Parallel,
    StopOnException
}
