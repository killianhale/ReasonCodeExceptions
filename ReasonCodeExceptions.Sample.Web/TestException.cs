namespace ReasonCodeExceptions.Sample.Web;

public class TestException : ReasonCodeException
{
    [SampleExceptionArguments("This is a test reason code.", null)]
    public TestException(string message, Exception? innerException = null) : base("TEST", message, innerException)
    {
    }
}