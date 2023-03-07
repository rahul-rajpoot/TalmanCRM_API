namespace BusinessTeir.Framework.DaoTier.Exception
{
    using System;

    public class DaoException : SystemException
    {
        public DaoException(Exception ex) : base(ex.ToString())
        {
        }

        public DaoException(String message) : base(message)
        {
        }

        public DaoException(String message, Exception cause) : base(message, cause)
        {
        }
    }
}