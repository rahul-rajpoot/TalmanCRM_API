namespace BusinessTeir.Framework.DaoTier.Exception
{
    using System;

    public class InvalidDaoArgumentException : SystemException
    {
        public InvalidDaoArgumentException(Exception ex) : base(ex.ToString())
        {
        }

        public InvalidDaoArgumentException(String message) : base(message)
        {
        }

        public InvalidDaoArgumentException(String message, Exception cause) : base(message, cause)
        {
        }
    }
}