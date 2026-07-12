using System;
using BuilderX.Abstractions.Enums;

namespace BuilderX.Core.Resolvers;

internal static class ProjectTemplateResolver
{
    public static string Resolve(ProjectType projectType)
    {
        switch (projectType)
        {
            case ProjectType.ClassLibrary:
                return "classlib";

            case ProjectType.Console:
                return "console";

            case ProjectType.Wpf:
                return "wpf";

            case ProjectType.WebApi:
                return "webapi";

            case ProjectType.Blazor:
                return "blazor";

            case ProjectType.Razor:
                return "razorclasslib";

            default:
                throw new NotSupportedException(
                    $"Project type '{projectType}' is not supported.");
        }
    }
}