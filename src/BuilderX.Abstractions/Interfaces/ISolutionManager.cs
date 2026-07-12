
using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Results;

namespace BuilderX.Abstractions.Interfaces;

public interface ISolutionManager
{
    Task<OperationResult> AddProjectAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default);
}