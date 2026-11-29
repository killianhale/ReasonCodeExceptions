using System.Diagnostics;
using ReasonCodeExceptions.Http.Models;
using ReasonCodeExceptions.Http.Services;
using ReasonCodeExceptions.Http.Utilities;

namespace ReasonCodeExceptions.Http;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register all problems found within the application
    /// </summary>
    public static IServiceCollection AddAppProblems(this IServiceCollection services)
    {
        var callingAssembly = new StackTrace().GetFrame(1)?.GetMethod()?.DeclaringType?.Assembly;

        if (callingAssembly == null) return services;

        // var reasonCodeExceptions = callingAssembly.GetTypes()
        //     .Where(type => type.IsSubclassOf(typeof(ReasonCodeException)))
        //     .Select(type =>
        //         {
        //             var instance = AssemblyUtility.GetInstanceFromType(type);
        //
        //             return (Type: type, Object: instance as ReasonCodeException);
        //         }
        //     )
        //     .Where(info => info.Object != null)
        //     .Select(info => new AppProblems.Description(info.Object!.ReasonCode, 500, info.Type.Name));

        services.AddSingleton<IProblemDetailsConverter, ProblemDetailsConverter>();
        services.AddSingleton<IAppProblemsService, AppProblemsService>(sp => sp.ResolveWith<AppProblemsService>(callingAssembly));

        return services;
    }
}