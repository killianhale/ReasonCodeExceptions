using System;
namespace ReasonCodeExceptions
{
    public class DataMiscException : DataException
    {
        private const string reasonCode = "MISC";

        public DataMiscException(string message) : base(reasonCode, message)
        {
        }

        public DataMiscException(string message, Exception innerException) : base(reasonCode, message, innerException)
        {
        }
    }
}
