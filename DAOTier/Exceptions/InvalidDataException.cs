
using System;
using System.Collections.Generic;
using System.Linq;

namespace DAOTier.Exceptions
{
    public class InvalidDataException : SystemException
    {
        public String message { get; set; }

        public InvalidDataException(String _message)
        {
            this.message = _message;
        }
        

    }    
}
