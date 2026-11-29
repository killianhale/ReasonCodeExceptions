using System;
namespace ReasonCodeExceptions
{
    public class DataException : ReasonCodeException
    {
        private const string ReasonCodePrefix = "D";

        public DataException(string message) : base(ReasonCodePrefix, message)
        {
        }

        public DataException(string message, Exception innerException) : base(ReasonCodePrefix, message, innerException)
        {
        }

        public DataException(string reasonCode, string message) : base($"{ReasonCodePrefix}{reasonCode}", message)
        {
        }

        public DataException(string reasonCode, string message, Exception innerException) : base($"{ReasonCodePrefix}{reasonCode}", message, innerException)
        {
        }
    }
}
