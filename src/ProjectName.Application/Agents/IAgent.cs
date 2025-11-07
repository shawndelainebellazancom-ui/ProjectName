namespace ProjectName.Application.Agents;

public interface IAgent<TRequest, TResponse>
{
    Task<TResponse> ExecuteAsync(TRequest request, CancellationToken ct = default);
}
