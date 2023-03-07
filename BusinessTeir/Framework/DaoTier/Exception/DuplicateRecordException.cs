namespace BusinessTeir.Framework.DaoTier.Exception
{
    using System;
    using Validation;

    public class DuplicateRecordException : ApplicationException
    {
        private ValidationErrors validationErrors;

        public DuplicateRecordException(String msg) : base(msg)
        {
        }

        public DuplicateRecordException(ValidationErrors validationErrors)
        {
            this.validationErrors = validationErrors;
        }

        public ValidationErrors GetValidationErrors()
        {
            return validationErrors;
        }
    }
}