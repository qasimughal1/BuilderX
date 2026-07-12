using System.Diagnostics;
using System.Text;
using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Models;

namespace BuilderX.Core.Infrastructure;

public class ProcessRunner : IProcessRunner
{
    public Task<ProcessResult> RunDotNetAsync(
        string arguments,
        string workingDirectory,
        CancellationToken cancellationToken = default)
    {
        return RunAsync(
            "dotnet",
            arguments,
            workingDirectory,
            cancellationToken);
    }

    public async Task<ProcessResult> RunAsync(
        string fileName,
        string arguments,
        string workingDirectory,
        CancellationToken cancellationToken = default)
    {
        var result = new ProcessResult();

        var output = new StringBuilder();
        var error = new StringBuilder();

        try
        {
            using (var process = new Process())
            {
                process.StartInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    WorkingDirectory = workingDirectory,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                process.OutputDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(e.Data))
                        output.AppendLine(e.Data);
                };

                process.ErrorDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(e.Data))
                        error.AppendLine(e.Data);
                };

                process.Start();

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

#if NET5_0_OR_GREATER
                await process.WaitForExitAsync(cancellationToken);
#else
                await Task.Run(() => process.WaitForExit(), cancellationToken);
#endif

                result.ExitCode = process.ExitCode;
            }
        }
        catch (Exception ex)
        {
            result.ExitCode = -1;
            error.AppendLine(ex.ToString());
        }

        result.StandardOutput = output.ToString();
        result.StandardError = error.ToString();

        return result;
    }
}