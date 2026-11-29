using System.Reflection;

namespace ReasonCodeExceptions.Http.Utilities;

internal static class EmbeddedResourceUtility
{
    public static Stream GetEmbeddedResource(string fileName)
    {
        var stream = typeof(EmbeddedResourceUtility).GetTypeInfo().Assembly
            .GetManifestResourceStream($"ReasonCodeExceptions.Http.Middleware.files.{fileName}");

        if (stream == null)
        {
            throw new ApplicationException("Resource not found");
        }

        return stream;
    }
}