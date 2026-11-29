using System.Reflection;
using Microsoft.OpenApi.Models;
using ReasonCodeExceptions.Http;
using Swashbuckle.AspNetCore.SwaggerUI;

var apiAssembly = Assembly.GetExecutingAssembly();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddAppProblems();

builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerExamplesFromAssemblies(apiAssembly);

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ContextRunner.Http Web Sample",
        Version = "v1",
        Description = "An sample API utilizing ContextRunner.Http."
    });

    var xmlFile = $"{apiAssembly.GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        
    options.IncludeXmlComments(xmlPath, true);
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseRouting();
app.MapControllers();
app.UseAuthorization();

app.UseProblemsUI();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocExpansion(DocExpansion.List);
    options.EnableDeepLinking();
                
    options.RoutePrefix = string.Empty;
    options.SwaggerEndpoint($"/swagger/v1/swagger.json", "Sample");
});

await app.RunAsync();
