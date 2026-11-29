using System;
namespace ReasonCodeExceptions
{
    public class AuthenticationException : ReasonCodeException
    {
        private const string ReasonCodePrefix = "AUTH";

        public AuthenticationException(string message) : base(ReasonCodePrefix, message)
        {
        }

        public AuthenticationException(string message, Exception innerException) : base(ReasonCodePrefix, message, innerException)
        {
        }

        public AuthenticationException(string reasonCode, string message) : base($"{ReasonCodePrefix}{reasonCode}", message)
        {
        }

        public AuthenticationException(string reasonCode, string message, Exception innerException) : base($"{ReasonCodePrefix}{reasonCode}", message, innerException)
        {
        }
    }
}
