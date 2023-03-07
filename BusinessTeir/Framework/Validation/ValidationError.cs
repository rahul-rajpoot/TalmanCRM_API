namespace BusinessTeir.Framework.Validation
{
    using System;

    public class ValidationError
    {
        private String _propertyName;
        private String[] _propertyValues;
        private String _propertyValue;
        private String _errorCode;
        private String _errorMessage;

        public String GetErrorCode()
        {
            return _errorCode;
        }

        public void SetErrorCode(String errorCode)
        {
            _errorCode = errorCode;
        }

        public String GetErrorMessage()
        {
            return _errorMessage;
        }

        public void SetErrorMessage(String errorMessage)
        {
            _errorMessage = errorMessage;
        }

        public String GetPropertyName()
        {
            return _propertyName;
        }

        public void SetPropertyName(String propertyName)
        {
            _propertyName = propertyName;
        }

        public String GetPropertyValue()
        {
            return _propertyValue;
        }

        public void SetPropertyValue(String propertyValue)
        {
            _propertyValue = propertyValue;
        }

        public String[] GetPropertyValues()
        {
            return _propertyValues;
        }

        public void SetPropertyValues(String[] propertyValues)
        {
            _propertyValues = propertyValues;
        }

        public String GetEncodedErrorMessage()
        {
            return encodeValue(_errorMessage);
        }

        private String encodeValue(String text1)
        {
            String tmp = text1;
            String tmpencoded = "";
            String tmpchar;
            int asciitmp;
            for (int i = 0; i < tmp.Length; i++)
            {
                asciitmp = tmp[i];
                tmpchar = "" + asciitmp;
                while (tmpchar.Length < 3)
                {
                    tmpchar = "0" + tmpchar;
                }
                tmpencoded = tmpencoded + tmpchar;
            }
            return tmpencoded;
        }
    }
}