using ReasonCodeExceptions.Http.Middleware;

namespace ReasonCodeExceptions.Http;

public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Register the ProblemsUI middleware with provided options
    /// </summary>
    public static IApplicationBuilder UseProblemsUI(this IApplicationBuilder app, ProblemsUIOptions? options = null)
    {
        return app.UseMiddleware<ProblemsUIMiddleware>();
    }
}