using Microsoft.AspNetCore.Mvc;

namespace ReasonCodeExceptions.Http.Models;

public record AppProblems
{
    public required Description[] ReasonCodeExceptions { get; set; }

    public record Description(string Id, string Name, ProblemDetails ProblemDetails, string[] References);
}