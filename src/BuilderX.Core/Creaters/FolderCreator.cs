using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Results;

namespace BuilderX.Core.Creators;

public class FolderCreator : IFolderCreator
{
    public Task<OperationResult> CreateFoldersAsync(
        GeneratorContext context,
        CancellationToken cancellationToken = default)
    {
        foreach (var folder in context.Folders)
        {
            var folderPath = string.IsNullOrWhiteSpace(folder.RelativePath)
                    ? folder.Name
                    : folder.RelativePath;

            var path = Path.Combine(
                context.ProjectDirectory,
                folderPath);

            Directory.CreateDirectory(path);
        }

        return Task.FromResult(
            OperationResult.Ok("Folders created successfully."));
    }
}