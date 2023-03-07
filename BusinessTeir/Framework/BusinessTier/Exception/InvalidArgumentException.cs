namespace BusinessTeir.Framework.BusinessTier.Exception
{
    using System;
    using Validation;
    using ApplicationException = BusinessTeir.Framework.DaoTier.Exception.ApplicationException;

    public class InvalidArgumentException : ApplicationException
    {
        private ValidationErrors validationErrors;

        public InvalidArgumentException(String msg) : base(msg)
        {
        }

        public InvalidArgumentException(ValidationErrors validationErrors)
        {
            this.validationErrors = validationErrors;
        }

        public ValidationErrors GetValidationErrors()
        {
            return validationErrors;
        }
    }
}