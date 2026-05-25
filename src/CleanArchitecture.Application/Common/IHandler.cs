namespace CleanArchitecture.Application.Common;

using CleanArchitecture.Application.Common.Results;

/// <summary>
/// Sample handler interface (for reference/auto-discovery)
/// Applications can implement handlers with custom signatures
/// </summary>
/// <typeparam name="TRequest">Request/Command/Query type</typeparam>
/// <typeparam name="TResponse">Response type</typeparam>
public interface IHandler<TRequest, TResponse>
{
    Task<Result<TResponse>> Handle(TRequest request);
}
