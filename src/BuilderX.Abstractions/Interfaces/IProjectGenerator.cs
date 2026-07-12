using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Results;

namespace BuilderX.Abstractions.Interfaces;

public interface IProjectGenerator
{
    Task<OperationResult> GenerateAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default);
}