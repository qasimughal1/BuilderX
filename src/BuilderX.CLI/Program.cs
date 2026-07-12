using BuilderX.Abstractions.Context;
using BuilderX.Abstractions.Enums;
using BuilderX.Abstractions.Interfaces;
using BuilderX.Abstractions.Models;
using BuilderX.Core.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace BuilderX.CLI
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var services = new ServiceCollection();

            services.AddBuilderXCore();

            IServiceProvider serviceProvider = services.BuildServiceProvider();

            var generator = serviceProvider.GetRequiredService<IProjectGenerator>();
            
            var context = new GeneratorContext
            {
                SolutionFile = @"D:\TestSolution\TestSolution.slnx",

                RelativeFolder = "src",

                RootNamespace = "ERP.Modules",

                ProjectName = "Inventory",

                ProjectType = ProjectType.ClassLibrary
            };

            context.ProjectReferences.Add(new ProjectReferenceInfo
            {
                Name = "BuilderX.Core",
                ProjectFile = @"D:\cs-projects\BuilderX\src\BuilderX.Core\BuilderX.Core.csproj"
            });

            context.ProjectReferences.Add(new ProjectReferenceInfo
            {
                Name = "BuilderX.Abstractions",
                ProjectFile = @"D:\cs-projects\BuilderX\src\BuilderX.Abstractions\BuilderX.Abstractions.csproj"
            });

            context.Packages.Add(new PackageInfo
            {
                Name = "Dapper"
            });

            context.Packages.Add(new PackageInfo
            {
                Name = "Microsoft.Extensions.DependencyInjection"
            });

            context.Packages.Add(new PackageInfo
            {
                Name = "Serilog",
                Version = "4.3.0"
            });

            context.Folders.Add(new FolderInfo
            {
                Name = "Entities"
            });

            context.Folders.Add(new FolderInfo
            {
                Name = "Interfaces"
            });

            context.Folders.Add(new FolderInfo
            {
                Name = "Services"
            });

            context.Folders.Add(new FolderInfo
            {
                Name = "Repositories"
            });

            context.Folders.Add(new FolderInfo
            {
                Name = "DTOs"
            });

            var result = await generator.GenerateAsync(context);


            Console.WriteLine(result.Message);
        }
    }
}
