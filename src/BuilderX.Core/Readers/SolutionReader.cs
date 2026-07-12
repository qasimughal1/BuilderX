using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Models;
using BuilderX.Abstractions.Results;

namespace BuilderX.Core.Readers;

public class SolutionReader : ISolutionReader
{
    public Task<OperationResult<IReadOnlyList<ProjectReferenceInfo>>> GetProjectsAsync(
        string solutionFile,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}