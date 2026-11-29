using Microsoft.AspNetCore.Mvc;

namespace ReasonCodeExceptions.Http.ConverterHandlers;

public interface IExceptionConverterHandler
{
    Type ExceptionType { get; }
    ProblemDetails Convert(Exception exception, IServiceProvider serviceProvider);
}

public abstract class BaseExceptionConverterHandler<T> : IExceptionConverterHandler where T : Exception
{
    public Type ExceptionType => typeof(T);

    public ProblemDetails Convert(Exception exception, IServiceProvider serviceProvider)
    {
        if (exception is not T typedException)
        {
            throw new InvalidCastException($"{exception.GetType().FullName} is not a {ExceptionType.FullName}");
        }
        
        return ConvertTypedException(typedException, serviceProvider);
    }
    
    protected abstract ProblemDetails ConvertTypedException(T exception, IServiceProvider serviceProvider);
}