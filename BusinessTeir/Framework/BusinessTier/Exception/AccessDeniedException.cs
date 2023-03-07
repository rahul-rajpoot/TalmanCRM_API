namespace BusinessTeir.Framework.BusinessTier.Exception
{
    using System;

    public class AccessDeniedException : ApplicationException
    {
        public AccessDeniedException(Exception ex)
            : base(ex.ToString())
        {
        }

        public AccessDeniedException(String message)
            : base(message)
        {
        }

        public AccessDeniedException(String message, Exception cause)
            : base(message, cause)
        {
        }
    }
}
