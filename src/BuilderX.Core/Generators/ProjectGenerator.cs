
using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Results;

namespace BuilderX.Core.Generators;

public class ProjectGenerator : IProjectGenerator
{
    private readonly IProjectCreator _projectCreator;
    private readonly ISolutionManager _solutionManager;
    private readonly IReferenceManager _referenceManager;
    private readonly INuGetManager _nuGetManager;
    private readonly IFolderCreator _folderCreator;

    public ProjectGenerator(
        IProjectCreator projectCreator,
        ISolutionManager solutionManager,
        IReferenceManager referenceManager,
        INuGetManager nuGetManager,
        IFolderCreator folderCreator)
    {
        _projectCreator = projectCreator;
        _solutionManager = solutionManager;
        _referenceManager = referenceManager;
        _nuGetManager = nuGetManager;
        _folderCreator = folderCreator;
    }

    public async Task<OperationResult> GenerateAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default)
    {
        OperationResult result;

        result = await _projectCreator.CreateProjectAsync(
            context,
            cancellationToken);

        if (!result.Success)
            return result;

        result = await _solutionManager.AddProjectAsync(
            context,
            cancellationToken);

        if (!result.Success)
            return result;

        result = await _referenceManager.AddReferencesAsync(
            context,
            cancellationToken);

        if (!result.Success)
            return result;

        result = await _nuGetManager.InstallPackagesAsync(
            context,
            cancellationToken);

        if (!result.Success)
            return result;

        result = await _folderCreator.CreateFoldersAsync(
            context,
            cancellationToken);

        if (!result.Success)
            return result;

        return OperationResult.Ok("Project generated successfully.");
    }
}