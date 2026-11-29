using ReasonCodeExceptions.Http.Middleware;
using ReasonCodeExceptions.Http.Utilities;

namespace ReasonCodeExceptions.Http;

public class ProblemsUIOptions
{
    /// <summary>
    /// Gets or sets a route prefix for accessing the swagger-ui
    /// </summary>
    public string RoutePrefix { get; set; } = "problems";
    
    /// <summary>
    /// Gets or sets a Stream function for retrieving the swagger-ui page
    /// </summary>
    public Func<Stream> IndexStream { get; set; } = () => EmbeddedResourceUtility.GetEmbeddedResource("index.html");
    
    /// <summary>
    /// Gets or sets a title for the swagger-ui page
    /// </summary>
    public string DocumentTitle { get; set; } = "Problems UI";

    /// <summary>
    /// Gets or sets additional content to place in the head of the swagger-ui page
    /// </summary>
    public string HeadContent { get; set; } = "";

    // /// <summary>
    // /// Gets the JavaScript config object, represented as JSON, that will be passed to the SwaggerUI
    // /// </summary>
    // public ConfigObject ConfigObject { get; set; } = new ConfigObject();
    
    /// <summary>
    /// Gets or sets the path or URL to the Swagger UI JavaScript bundle file.
    /// </summary>
    public string ScriptBundlePath { get; set; } = "./swagger-ui-bundle.js";

    /// <summary>
    /// Gets or sets the path or URL to the Swagger UI JavaScript standalone presets file.
    /// </summary>
    public string ScriptPresetsPath { get; set; } = "./swagger-ui-standalone-preset.js";

    /// <summary>
    /// Gets or sets the path or URL to the Swagger UI CSS file.
    /// </summary>
    public string StylesPath { get; set; } = "./styles.css";

}