using System.Collections.Generic;
using System.IO;
using BuilderX.Abstractions.Enums;
using BuilderX.Abstractions.Models;

namespace BuilderX.Abstractions.Context
{
    public class GeneratorContext
    {
        /// <summary>
        /// Full path of the selected solution (.sln).
        /// </summary>
        public string SolutionFile { get; set; } = string.Empty;

        /// <summary>
        /// Folder relative to the solution directory.
        /// Examples:
        /// ""
        /// "src"
        /// "Modules"
        /// "src\\Modules"
        /// </summary>
        public string? RelativeFolder { get; set; }

        /// <summary>
        /// Project name.
        /// Example:
        /// Inventory
        /// </summary>
        public string ProjectName { get; set; } = string.Empty;

        /// <summary>
        /// Root namespace.
        /// Example:
        /// ERP.Modules
        /// </summary>
        public string RootNamespace { get; set; } = string.Empty;

        /// <summary>
        /// Project template/type.
        /// </summary>
        public ProjectType ProjectType { get; set; }

        /// <summary>
        /// Add the generated project to the selected solution.
        /// </summary>
        public bool AddToSolution { get; set; } = true;

        /// <summary>
        /// Create a README.md file.
        /// </summary>
        public bool CreateReadme { get; set; }

        /// <summary>
        /// Selected project references.
        /// </summary>
        public List<ProjectReferenceInfo> ProjectReferences { get; set; }
            = new List<ProjectReferenceInfo>();

        /// <summary>
        /// Selected NuGet packages.
        /// </summary>
        public List<PackageInfo> Packages { get; set; }
            = new List<PackageInfo>();

        /// <summary>
        /// Selected folders.
        /// </summary>
        public List<FolderInfo> Folders { get; set; }
            = new List<FolderInfo>();

        /// <summary>
        /// Directory containing the solution.
        /// </summary>
        public string SolutionFolder
        {
            get
            {
                return Path.GetDirectoryName(SolutionFile) ?? string.Empty;
            }
        }

        /// <summary>
        /// Target folder where the project will be created.
        /// </summary>
        public string OutputFolder
        {
            get
            {
                if (string.IsNullOrWhiteSpace(RelativeFolder))
                    return SolutionFolder;

                return Path.Combine(SolutionFolder, RelativeFolder);
            }
        }

        /// <summary>
        /// Full project name.
        /// Example:
        /// ERP.Modules.Inventory
        /// </summary>
        public string FullProjectName
        {
            get
            {
                return string.IsNullOrWhiteSpace(RootNamespace)
                    ? ProjectName
                    : $"{RootNamespace}.{ProjectName}";
            }
        }

        /// <summary>
        /// Default namespace.
        /// </summary>
        public string Namespace
        {
            get
            {
                return FullProjectName;
            }
        }

        /// <summary>
        /// Directory where the project will be created.
        /// Example:
        /// D:\Projects\ERP\src\ERP.Modules.Inventory
        /// </summary>
        public string ProjectDirectory
        {
            get
            {
                return Path.Combine(OutputFolder, FullProjectName);
            }
        }

        /// <summary>
        /// Full path of the generated .csproj file.
        /// </summary>
        public string ProjectFile
        {
            get
            {
                return Path.Combine(ProjectDirectory, $"{FullProjectName}.csproj");
            }
        }
    }
}

