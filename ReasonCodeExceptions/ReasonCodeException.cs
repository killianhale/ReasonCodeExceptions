using System;
namespace ReasonCodeExceptions
{
    public class ReasonCodeException : Exception
    {
        [SampleExceptionArguments("CODE", "This is a test reason code.", null)]
        public ReasonCodeException(string reasonCode, string message, Exception? innerException = null) : base(message, innerException)
        {
            ReasonCode = reasonCode;
        }

        public string ReasonCode { get; protected set; }
    }
}
