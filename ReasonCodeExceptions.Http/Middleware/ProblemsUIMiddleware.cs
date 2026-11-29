using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.StaticFiles;
using ReasonCodeExceptions.Http.Models;
using ReasonCodeExceptions.Http.Services;
using ReasonCodeExceptions.Http.Utilities;

namespace ReasonCodeExceptions.Http.Middleware;

public class ProblemsUIMiddleware
{
    private readonly ProblemsUIOptions _options;
    private readonly StaticFileMiddleware _staticFileMiddleware;
    private readonly AppProblems _appProblems;
    // private readonly JsonSerializerOptions _jsonSerializerOptions;

    public ProblemsUIMiddleware(
        RequestDelegate next,
        IWebHostEnvironment hostingEnv,
        ILoggerFactory loggerFactory,
        IAppProblemsService appProblemsService,
        ProblemsUIOptions? options = null)
    {
        _appProblems = appProblemsService.GetAppProblems();
        
        _options = options ?? new ProblemsUIOptions();

        _staticFileMiddleware = StaticFileMiddlewareBuilder.Build(next, hostingEnv, loggerFactory, _options);
        

        // if (options.JsonSerializerOptions != null)
        // {
        //     _jsonSerializerOptions = options.JsonSerializerOptions;
        // }
    }
    
    public async Task Invoke(HttpContext httpContext)
    {
        var httpMethod = httpContext.Request.Method;
        var path = httpContext.Request.Path.Value;

        if (HttpMethods.IsGet(httpMethod) && path != null)
        {
            // If the RoutePrefix is requested (with or without trailing slash), redirect to index URL
            if (Regex.IsMatch(path, $"^/?{Regex.Escape(_options.RoutePrefix)}/?$", RegexOptions.IgnoreCase))
            {
                // Use relative redirect to support proxy environments
                var relativeIndexUrl = string.IsNullOrEmpty(path) || path.EndsWith("/")
                    ? "index.html"
                    : $"{path.Split('/').Last()}/index.html";
                
                httpContext.Response.StatusCode = StatusCodes.Status301MovedPermanently;
                httpContext.Response.Headers.Location = relativeIndexUrl;
                return;
            }

            var match = Regex.Match(path, $"^/{Regex.Escape(_options.RoutePrefix)}/?(index.(html|js))$", RegexOptions.IgnoreCase);

            if (match.Success)
            {
                await RespondWithFile(httpContext.Response, match.Groups[1].Value);
                return;
            }
        }

        await _staticFileMiddleware.Invoke(httpContext);
    }
    
    private async Task RespondWithFile(HttpResponse response, string fileName)
    {
        response.StatusCode = 200;

        Stream stream;

        if (fileName == "index.js")
        {
            response.ContentType = "application/javascript;charset=utf-8";
            stream = EmbeddedResourceUtility.GetEmbeddedResource(fileName);
        }
        else if (fileName == "styles.css")
        {
            response.ContentType = "text/css;charset=utf-8";
            stream = EmbeddedResourceUtility.GetEmbeddedResource(fileName);
        }
        else
        {
            response.ContentType = "text/html;charset=utf-8";
            stream = _options.IndexStream();
        }

        await using (stream)
        {
            using var reader = new StreamReader(stream);

            // Inject arguments before writing to response
            var content = new StringBuilder(await reader.ReadToEndAsync());
            foreach (var entry in GetIndexArguments())
            {
                content.Replace(entry.Key, entry.Value);
            }

            await response.WriteAsync(content.ToString(), Encoding.UTF8);
        }
    }

    private Dictionary<string, string> GetIndexArguments()
    {
        var appProblems = JsonSerializer.Serialize(_appProblems);
        
        return new Dictionary<string, string>
        {
            { "%(DocumentTitle)", _options.DocumentTitle },
            { "%(HeadContent)", _options.HeadContent },
            { "%(StylesPath)", _options.StylesPath },
            { "%(ScriptBundlePath)", _options.ScriptBundlePath },
            { "%(ScriptPresetsPath)", _options.ScriptPresetsPath },
            { "%(AppProblemsObject)", appProblems },
        };
    }
}