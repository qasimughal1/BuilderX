using BuilderX.Abstractions.Interfaces;
using BuilderX.Core.Creators;
using BuilderX.Core.Generators;
using BuilderX.Core.Infrastructure;
using BuilderX.Core.Managers;
using BuilderX.Core.Readers;
using Microsoft.Extensions.DependencyInjection;

namespace BuilderX.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBuilderXCore(this IServiceCollection services)
    {
        services.AddSingleton<IProjectGenerator, ProjectGenerator>();
        services.AddSingleton<IProcessRunner, ProcessRunner>();

        services.AddTransient<ISolutionReader, SolutionReader>();

        services.AddTransient<IProjectCreator, ProjectCreator>();

        services.AddTransient<ISolutionManager, SolutionManager>();

        services.AddTransient<IReferenceManager, ReferenceManager>();

        services.AddTransient<INuGetManager, NuGetManager>();

        services.AddTransient<IFolderCreator, FolderCreator>();

        return services;
    }
}