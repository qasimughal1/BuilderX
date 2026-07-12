using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Results;
using BuilderX.Core.Infrastructure;

namespace BuilderX.Core.Creators;

public class ProjectCreator : IProjectCreator
{
    private readonly IProcessRunner _processRunner;

    public ProjectCreator(IProcessRunner processRunner)
    {
        _processRunner = processRunner;
    }

    public async Task<OperationResult> CreateProjectAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(context.OutputFolder);

        var arguments = DotNetArguments.NewProject(
            context.ProjectType,
            context.FullProjectName);

        var result = await _processRunner.RunDotNetAsync(
            arguments,
            context.OutputFolder,
            cancellationToken);

        if (!result.Success)
        {
            return OperationResult.Fail(result.StandardError);
        }

        return OperationResult.Ok("Project created successfully.");
    }
}