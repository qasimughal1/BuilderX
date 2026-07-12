using System.Threading;
using System.Threading.Tasks;
using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Results;

namespace BuilderX.Abstractions.Interfaces;

public interface IReferenceManager
{
    Task<OperationResult> AddReferencesAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default);
}