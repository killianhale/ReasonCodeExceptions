using System.Reflection;
using ReasonCodeExceptions.Http.Models;
using ReasonCodeExceptions.Http.Utilities;

namespace ReasonCodeExceptions.Http.Services;

public interface IAppProblemsService
{
    AppProblems GetAppProblems();
    IEnumerable<AppProblems.Description> GetAppProblemDescriptions();
}

public class AppProblemsService : IAppProblemsService
{
    private readonly IProblemDetailsConverter _problemDetailsConverter;
    private readonly Assembly _assembly;

    public AppProblemsService(IProblemDetailsConverter problemDetailsConverter, Assembly assembly)
    {
        _problemDetailsConverter = problemDetailsConverter;
        _assembly = assembly;
    }

    public AppProblems GetAppProblems()
    {
        return new AppProblems
        {
            ReasonCodeExceptions = GetAppProblemDescriptions().ToArray()
        };
    }
    
    public IEnumerable<AppProblems.Description> GetAppProblemDescriptions()
    {
        return GetMapForExceptionsLoadedInAssembly(_assembly)
            .MergeWith(GetMapForExceptionsInXmlComments(_assembly))
            .Select(exMap =>
                {
                    var instance = AssemblyUtility.GetInstanceFromType(exMap.Key) as Exception;

                    return (Type: exMap.Key, References: exMap.Value, Object: instance);
                }
            )
            .Where(info => info.Object != null)
            .Select(info =>
            {
                var problemDetails = _problemDetailsConverter.ToProblemDetails(info.Object!, false);
                
                return (Type: info.Type, References: info.References, Object: info.Object, ProblemDetails: problemDetails);
            })
            .Select((info, i) => new AppProblems.Description(
                $"Err-{i}",
                info.Type.Name,
                info.ProblemDetails,
                info.References.ToArray()
            ));
    }
    
    private static Dictionary<Type, IList<string>> GetMapForExceptionsLoadedInAssembly(Assembly assembly)
    {
        return AssemblyUtility.GetAllExceptions()
            .ToDictionary(
                type => type,
                IList<string> (_) => new List<string>()
            );
    }

    private static Dictionary<Type, IList<string>> GetMapForExceptionsInXmlComments(Assembly assembly)
    {
        return XmlDocumentationUtility.GetExceptionReferences(assembly)
            .Select(KeyValuePair<Type, IList<string>>? (exPair) =>
            {
                var type = AssemblyUtility.FindTypeByName(exPair.Key);
                
                return type != null
                    ? new KeyValuePair<Type, IList<string>>(type, exPair.Value)
                    : null;
            })
            .Where(exPair => exPair != null)
            .Select(exPair => (KeyValuePair<Type, IList<string>>)exPair!)
            .ToDictionary(
                exPair => exPair.Key,
                exPair => exPair.Value
            );
    }
}