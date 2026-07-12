using System.Threading;
using System.Threading.Tasks;
using BuilderX.Abstractions.Models;

namespace BuilderX.Abstractions.Interfaces;

public interface IProcessRunner
{
    Task<ProcessResult> RunAsync(
        string fileName,
        string arguments,
        string workingDirectory,
        CancellationToken cancellationToken = default);

    Task<ProcessResult> RunDotNetAsync(
        string arguments,
        string workingDirectory,
        CancellationToken cancellationToken = default);
}