namespace BusinessTeir.Framework.DaoTier.Exception
{
    using System;
    using System.Collections;
    using System.Diagnostics;

    [Serializable]
    public class ApplicationException : Exception
    {
        private StackTrace stackTrace = null;

        private String exceptionTrace = null;

        private String exceptionMessage = null;

        private IList errorOzCodes = new ArrayList(0);

        public ApplicationException()
        {
        }

        public ApplicationException(Exception ex) : base(ex.ToString())
        {
            stackTrace = new StackTrace(ex);
            exceptionTrace = ex.ToString();
            exceptionMessage = ex.Message;
        }

        public ApplicationException(String message) : base(message)
        {
            exceptionMessage = message;
        }

        public ApplicationException(String message, Exception cause) : base(message, cause)
        {
            stackTrace = new StackTrace(cause);
            exceptionTrace = cause.ToString();
            exceptionMessage = cause.Message;
        }

        public String[] GetErrorOzCode()
        {
            var elements = new String[errorOzCodes.Count];
            errorOzCodes.CopyTo(elements, 0);
            return elements;
        }

        public void SetErrorOzCode(String errorOzCode)
        {
            errorOzCodes.Add(errorOzCode);
        }

        public String GetExceptionMessage()
        {
            return exceptionMessage;
        }

        public void SetExceptionMessage(String exceptionMessage)
        {
            this.exceptionMessage = exceptionMessage;
        }

        public String GetExceptionTrace()
        {
            return exceptionTrace;
        }

        public void SetExceptionTrace(String exceptionTrace)
        {
            this.exceptionTrace = exceptionTrace;
        }

        public StackTrace GetStackTrace()
        {
            return stackTrace;
        }

        public void SetStackTrace(StackTrace stackTrace)
        {
            this.stackTrace = stackTrace;
        }
    }
}