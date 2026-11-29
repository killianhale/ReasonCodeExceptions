using System;
namespace ReasonCodeExceptions
{
    public class EnvironmentException : ReasonCodeException
    {
        private const string ReasonCodePrefix = "EN";

        public EnvironmentException(string message) : base(ReasonCodePrefix, message)
        {
        }

        public EnvironmentException(string message, Exception innerException) : base(ReasonCodePrefix, message, innerException)
        {
        }

        public EnvironmentException(string reasonCode, string message) : base($"{ReasonCodePrefix}{reasonCode}", message)
        {
        }

        public EnvironmentException(string reasonCode, string message, Exception innerException) : base($"{ReasonCodePrefix}{reasonCode}", message, innerException)
        {
        }
    }
}
