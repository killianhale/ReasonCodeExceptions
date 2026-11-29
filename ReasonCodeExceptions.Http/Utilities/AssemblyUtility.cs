namespace ReasonCodeExceptions.Http.Utilities;

internal class AssemblyUtility
{
    public static IEnumerable<Type> GetAllExceptions()
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .Reverse()
            .SelectMany(assembly =>
            {
                return assembly.GetTypes()
                    .Where(t => t.IsSubclassOf(typeof(Exception)));
            });
    }
    
    public static Type? FindTypeByName(string typeName)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .Reverse()
            .Select(assembly => assembly.GetType(typeName))
            .FirstOrDefault(t => t != null);
    }

    public static object? GetInstanceFromType(Type? type)
    {
        if (type == null) return null;
        
        var ctors = type.GetConstructors();
                    
        object? instance = null;

        foreach (var ctor in ctors)
        {
            if (ctor.GetParameters().Length == 0) {
                instance = ctor.Invoke(null);
                break;
            }
            if (ctor.GetParameters().Length == 1 && ctor.GetParameters()[0].Name == "message") {
                instance = ctor.Invoke(["An error has occurred."]);
                break;
            }

            var sampleAttribute = (SampleExceptionArgumentsAttribute?)ctor.GetCustomAttributes(typeof(SampleExceptionArgumentsAttribute), false)
                .FirstOrDefault();

            if (sampleAttribute == null) continue;
                        
            instance = ctor.Invoke(sampleAttribute.Arguments);
            break;
        }

        return instance;
    }
}