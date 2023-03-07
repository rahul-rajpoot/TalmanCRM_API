namespace BusinessTeir.Framework.BusinessTier.Exception
{
    using System;

    public class AuthenticationFailureException : ApplicationException
    {
        public AuthenticationFailureException(Exception ex)
            : base(ex.ToString())
        {
        }

        public AuthenticationFailureException(String message)
            : base(message)
        {
        }

        public AuthenticationFailureException(String message, Exception cause)
            : base(message, cause)
        {
        }
    }
}
