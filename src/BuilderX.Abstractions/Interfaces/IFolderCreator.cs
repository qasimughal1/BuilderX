
using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Results;

namespace BuilderX.Abstractions.Interfaces;

public interface IFolderCreator
{
    Task<OperationResult> CreateFoldersAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default);
}