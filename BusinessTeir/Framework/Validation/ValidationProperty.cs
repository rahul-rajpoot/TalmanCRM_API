namespace BusinessTeir.Framework.Validation
{
    using System;

    public class ValidationProperty
    {
        private String name;
        private String validationType;
        private int lowerIntegerBound;
        private int upperIntegerBound;
        private float lowerFloatBound;
        private float upperFloatBound;

        public ValidationProperty(String name, String validationType)
        {
            this.name = name;
            this.validationType = validationType;
        }

        public ValidationProperty(String name, String validationType, int lowerIntegerBound, int upperIntegerBound)
        {
            this.name = name;
            this.validationType = validationType;
            this.lowerIntegerBound = lowerIntegerBound;
            this.upperIntegerBound = upperIntegerBound;
        }

        public ValidationProperty(String name, String validationType, float lowerFloatBound, float upperFloatBound)
        {
            this.name = name;
            this.validationType = validationType;
            this.lowerFloatBound = lowerFloatBound;
            this.upperFloatBound = upperFloatBound;
        }

        public String GetName()
        {
            return name;
        }

        public void SetName(String name)
        {
            this.name = name;
        }

        public String GetValidationType()
        {
            return validationType;
        }

        public void SetValidationType(String type)
        {
            validationType = type;
        }

        public int GetLowerIntegerBound()
        {
            return lowerIntegerBound;
        }

        public void SetLowerIntegerBound(int lowerBound)
        {
            lowerIntegerBound = lowerBound;
        }

        public int GetUpperIntegerBound()
        {
            return upperIntegerBound;
        }

        public void SetUpperIntegerBound(int upperBound)
        {
            upperIntegerBound = upperBound;
        }

        public float GetLowerFloatBound()
        {
            return lowerFloatBound;
        }

        public void SetLowerFloatBound(float lowerFloatBound)
        {
            this.lowerFloatBound = lowerFloatBound;
        }

        public float GetUpperFloatBound()
        {
            return upperFloatBound;
        }

        public void SetUpperFloatBound(float upperFloatBound)
        {
            this.upperFloatBound = upperFloatBound;
        }
    }
}