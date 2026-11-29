using System;

namespace ReasonCodeExceptions;

public class SampleExceptionArgumentsAttribute : Attribute
{
    public SampleExceptionArgumentsAttribute(params object?[] arguments)
    {
        Arguments = arguments;
    }
    
    public object?[] Arguments { get; init; }
}