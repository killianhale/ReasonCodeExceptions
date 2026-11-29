using System;
namespace ReasonCodeExceptions
{
    public class AuthPermissionsException : AuthenticationException
    {
        private const string reasonCode = "P";

        public AuthPermissionsException(string message) : base(reasonCode, message)
        {
        }

        public AuthPermissionsException(string message, Exception innerException) : base(reasonCode, message, innerException)
        {
        }
    }
}
