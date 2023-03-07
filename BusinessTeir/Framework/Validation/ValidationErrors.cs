namespace BusinessTeir.Framework.Validation
{
    using System;
    using System.Collections;

    public class ValidationErrors
    {
        private readonly Hashtable validationErrors = new Hashtable();

        public Hashtable GetValidationErrors()
        {
            return validationErrors;
        }

        public void AddValidationError(String propertyName, ValidationError validationError)
        {
            try
            {
                validationErrors.Add(propertyName, validationError);
            }
            catch (Exception e)
            {

            }
        }

        public void Add(ValidationErrors errors)
        {
            if (errors != null && errors.GetValidationErrors() != null)
            {
                Hashtable table = errors.GetValidationErrors();
                IEnumerator keys = table.Keys.GetEnumerator();
                while (keys.MoveNext())
                {
                    try
                    {
                        validationErrors.Add(keys.Current, table[keys.Current]);
                    }
                    catch (Exception e)
                    {

                    }
                }
            }
        }

        public void RemoveValidationError(String propertyName)
        {
            validationErrors.Remove(propertyName);
        }
    }
}