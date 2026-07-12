using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Results;
using BuilderX.Core.Infrastructure;

namespace BuilderX.Core.Managers;

public class SolutionManager : ISolutionManager
{
    private readonly IProcessRunner _processRunner;

    public SolutionManager(IProcessRunner processRunner)
    {
        _processRunner = processRunner;
    }

    public async Task<OperationResult> AddProjectAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default)
    {
        if (!context.AddToSolution)
            return OperationResult.Ok();

        var arguments = DotNetArguments.AddToSolution(
            context.SolutionFile,
            context.ProjectFile);

        var result = await _processRunner.RunDotNetAsync(
            arguments,
            context.SolutionFolder,
            cancellationToken);

        if (!result.Success)
            return OperationResult.Fail(result.StandardError);

        return OperationResult.Ok("Project added to solution.");
    }
}