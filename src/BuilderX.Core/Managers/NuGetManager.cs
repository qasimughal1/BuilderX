using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Results;
using BuilderX.Core.Infrastructure;

namespace BuilderX.Core.Managers;

public class NuGetManager : INuGetManager
{
    private readonly IProcessRunner _processRunner;

    public NuGetManager(IProcessRunner processRunner)
    {
        _processRunner = processRunner;
    }

    public async Task<OperationResult> InstallPackagesAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default)
    {
        foreach (var package in context.Packages)
        {
            var arguments = DotNetArguments.AddPackage(
                context.ProjectFile,
                package.Name,
                package.Version);

            var result = await _processRunner.RunDotNetAsync(
                arguments,
                context.ProjectDirectory,
                cancellationToken);

            if (!result.Success)
            {
                return OperationResult.Fail(
                    $"Failed to install package '{package.Name}'.{Environment.NewLine}{result.StandardError}");
            }
        }

        return OperationResult.Ok("NuGet packages installed successfully.");
    }
}