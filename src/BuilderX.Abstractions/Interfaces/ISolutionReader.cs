using BuilderX.Abstractions.Models;
using BuilderX.Abstractions.Results;

namespace BuilderX.Abstractions.Interfaces;

public interface ISolutionReader
{
    Task<OperationResult<IReadOnlyList<ProjectReferenceInfo>>> GetProjectsAsync(
        string solutionFile,
        CancellationToken cancellationToken = default);
}