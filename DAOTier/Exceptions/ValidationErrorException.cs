using System;
using System.Collections.Generic;
using System.Linq;

namespace DAOTier.Exceptions
{
    public class ValidationErrorException : SystemException
    {
        private Dictionary<String, ValidationError> errors { get; set; }
        
        public ValidationErrorException()
        {
            this.errors = new Dictionary<String, ValidationError>();
        }

        public void AddValidationError(String propertyName, ValidationError validationError)
        {
            this.errors.Add(propertyName, validationError);
        }

        public void AddValidationError(String propertyName, String errorMessage)
        {
            this.errors.Add(propertyName, new ValidationError(propertyName, errorMessage));
        }

        public void Add(ValidationErrorException errors)
        {
            if (errors != null && errors.errors != null)
            {
                this.errors = this.errors.Union(errors.errors).ToDictionary(k => k.Key, v => v.Value);
            }
        }

        public void RemoveValidationError(String propertyName)
        {
            this.errors.Remove(propertyName);
        }
        
        public List<ValidationError> GetValidationErrors()
        {
            return this.errors.Values.ToList();
        }

    }

    public class ValidationError
    {
        public String propertyName { get; set; }
        public String propertyValues { get; set; }
        public String propertyValue { get; set; }
        public String errorCode { get; set; }
        public String errorMessage { get; set; }

        public ValidationError()
        {
        }

        public ValidationError(String propertyName, String errorMessage)
        {
            this.propertyName = propertyName;
            this.errorMessage = errorMessage;
        }
    }
}
