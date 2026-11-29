using Microsoft.AspNetCore.Mvc;
using ReasonCodeExceptions.Http.ConverterHandlers;

namespace ReasonCodeExceptions.Http;

public interface IProblemDetailsConverter
{
    void AddHandler(IExceptionConverterHandler handler, bool addToFront = false);
    void RemoveHandler(IExceptionConverterHandler handler);
    ProblemDetails ToProblemDetails(Exception ex, bool shouldLog = true);
}

public class ProblemDetailsConverter(
        IServiceProvider serviceProvider,
        ILogger<ProblemDetailsConverter> logger
    ) : IProblemDetailsConverter
{
    private readonly List<IExceptionConverterHandler> _handlers = [
        new ExceptionWithHttpStatusConverterHandler<ArgumentException>(StatusCodes.Status400BadRequest),
        new ExceptionWithHttpStatusConverterHandler<System.Security.Authentication.AuthenticationException>(StatusCodes.Status401Unauthorized),
        
        new ExceptionWithHttpStatusConverterHandler<AuthenticationException>(StatusCodes.Status401Unauthorized),
        new ExceptionWithHttpStatusConverterHandler<AuthPermissionsException>(StatusCodes.Status403Forbidden),
        
        new ExceptionWithHttpStatusConverterHandler<DataException>(StatusCodes.Status500InternalServerError),
        new ExceptionWithHttpStatusConverterHandler<DataConflictException>(StatusCodes.Status409Conflict),
        new ExceptionWithHttpStatusConverterHandler<DataMiscException>(StatusCodes.Status400BadRequest),
        new ExceptionWithHttpStatusConverterHandler<DataNotFoundException>(StatusCodes.Status404NotFound),
        
        new ExceptionWithHttpStatusConverterHandler<EnvironmentException>(StatusCodes.Status500InternalServerError),
        new ExceptionWithHttpStatusConverterHandler<ServiceException>(StatusCodes.Status500InternalServerError),
        new ExceptionWithHttpStatusConverterHandler<InternalServiceException>(StatusCodes.Status500InternalServerError),
        new ExceptionWithHttpStatusConverterHandler<ServiceAuthenticationException>(StatusCodes.Status500InternalServerError),
        new ExceptionWithHttpStatusConverterHandler<ServiceConnectionException>(StatusCodes.Status500InternalServerError),
        new ExceptionWithHttpStatusConverterHandler<ServiceStateException>(StatusCodes.Status500InternalServerError),
        new ExceptionWithHttpStatusConverterHandler<ServiceTimeoutException>(StatusCodes.Status504GatewayTimeout),
    ];

    public void AddHandler(IExceptionConverterHandler handler, bool addToFront = false)
    {
        if (addToFront)
        {
            _handlers.Insert(0, handler);
        }
        else
        {
            _handlers.Add(handler);
        }
    }

    public void RemoveHandler(IExceptionConverterHandler handler)
    {
        _handlers.Remove(handler);
    }

    public ProblemDetails ToProblemDetails(Exception ex, bool shouldLog = true)
    {
        Log(shouldLog, LogLevel.Information, null, 
            "Converting exception of type {exceptionType} to a Problem Details response...", ex.GetType().Name);

        var type = ex.GetType();
        var handlerForType = _handlers.Find(handler => handler.ExceptionType == type);
        var handlerForBaseType = _handlers.Find(handler => handler.ExceptionType == type.BaseType);
        var handler = handlerForType ?? handlerForBaseType;

        var problems = handler != null
            ? handler.Convert(ex, serviceProvider)
            : ExceptionWithHttpStatusConverterHandler.ConvertException(ex);
        
        problems.Status ??= StatusCodes.Status500InternalServerError;
        
        var logLevel = problems.Status >= 500 ? LogLevel.Error : LogLevel.Warning;

        Log(shouldLog, logLevel, ex,
            "The exception was converted to a Problem Details response. StatusCode: {statusCode} Error: {error}",
            problems.Status, ex.Message);

        return problems;
    }

    private void Log(bool shouldLog, LogLevel logLevel, Exception? ex, string message, params object[] args)
    {
        if (shouldLog)
        {
            logger.Log(logLevel, ex, message, args);
        }
    }
}