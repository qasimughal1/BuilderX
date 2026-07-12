using BuilderX.Abstractions.Enums;
using BuilderX.Core.Resolvers;

namespace BuilderX.Core.Infrastructure;

internal static class DotNetArguments
{
    public static string NewProject(ProjectType projectType, string projectName)
    {
        var template = ProjectTemplateResolver.Resolve(projectType);

        return $"new {template} -n \"{projectName}\"";
    }

    public static string AddToSolution(string solutionFile, string projectFile)
    {
        return $"sln \"{solutionFile}\" add \"{projectFile}\"";
    }

    public static string AddReference(string projectFile, string referenceProject)
    {
        return $"add \"{projectFile}\" reference \"{referenceProject}\"";
    }

    public static string AddPackage(
        string projectFile,
        string packageName,
        string version = "")
    {
        if (string.IsNullOrWhiteSpace(version))
            return $"add \"{projectFile}\" package {packageName}";

        return $"add \"{projectFile}\" package {packageName} --version {version}";
    }
}