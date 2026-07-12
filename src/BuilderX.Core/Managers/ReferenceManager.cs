using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Results;
using BuilderX.Core.Infrastructure;

namespace BuilderX.Core.Managers;

public class ReferenceManager : IReferenceManager
{
    private readonly IProcessRunner _processRunner;

    public ReferenceManager(IProcessRunner processRunner)
    {
        _processRunner = processRunner;
    }

    public async Task<OperationResult> AddReferencesAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default)
    {
        foreach (var reference in context.ProjectReferences)
        {
            var arguments = DotNetArguments.AddReference(
                context.ProjectFile,
                reference.ProjectFile);

            var result = await _processRunner.RunDotNetAsync(
                arguments,
                context.ProjectDirectory,
                cancellationToken);

            if (!result.Success)
            {
                return OperationResult.Fail(result.StandardError);
            }
        }

        return OperationResult.Ok("Project references added successfully.");
    }
}