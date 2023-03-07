namespace BusinessTeir.Framework.DaoTier.Exception
{
    using System;
    using Validation;

    public class RecordNotFoundException : SystemException
    {
        private ValidationErrors validationErrors;

        public RecordNotFoundException(String msg) : base(msg)
        {
        }

        public RecordNotFoundException(ValidationErrors validationErrors)
        {
            this.validationErrors = validationErrors;
        }

        public ValidationErrors GetValidationErrors()
        {
            return validationErrors;
        }

        public RecordNotFoundException(Exception ex) : base(ex.ToString())
        {
        }

        public RecordNotFoundException(String message, Exception cause) : base(message, cause)
        {
        }
    }
}