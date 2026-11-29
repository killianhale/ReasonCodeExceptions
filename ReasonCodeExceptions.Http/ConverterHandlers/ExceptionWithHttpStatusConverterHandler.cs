using Microsoft.AspNetCore.Mvc;

namespace ReasonCodeExceptions.Http.ConverterHandlers;

public class ExceptionWithHttpStatusConverterHandler<T>(int httpStatusCode) : BaseExceptionConverterHandler<T> where T : Exception
{
    protected override ProblemDetails ConvertTypedException(T exception, IServiceProvider serviceProvider)
    {
        return ExceptionWithHttpStatusConverterHandler.ConvertException(exception, httpStatusCode);
    }
}

public class ExceptionWithHttpStatusConverterHandler(int httpStatusCode) : BaseExceptionConverterHandler<Exception>
{
    protected override ProblemDetails ConvertTypedException(Exception exception, IServiceProvider serviceProvider)
    {
        return ConvertException(exception, httpStatusCode);
    }

    internal static ProblemDetails ConvertException(Exception exception, int? statusCode = null)
    {
        return new ProblemDetails
        {
            Title = exception.GetType().Name,
            Detail = exception.Message,
            Status = statusCode ?? StatusCodes.Status500InternalServerError,
        };
    }
}