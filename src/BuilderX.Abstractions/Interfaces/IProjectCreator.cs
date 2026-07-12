

using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Results;

namespace BuilderX.Abstractions.Interfaces
{
    public interface IProjectCreator
    {
        Task<OperationResult> CreateProjectAsync(
            GeneratorContext context,
            CancellationToken cancellationToken = default);
    }
}
