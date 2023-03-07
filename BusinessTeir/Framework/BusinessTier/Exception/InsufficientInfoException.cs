using System;
using System.Collections;

namespace BusinessTeir.Framework.BusinessTier.Exception
{
  

    public class InsufficientInfoException : ApplicationException
    {
        private IList errorMsgs = new ArrayList();

        public InsufficientInfoException(String errorMsg)
        {
            errorMsgs.Add(errorMsg);
        }

        public InsufficientInfoException(IList errorMsgs)
        {
            this.errorMsgs = errorMsgs;
        }

        public IList GetErrorMsgs()
        {
            return errorMsgs;
        }

        public String GetConcatErrorMsg()
        {
            String msg = "";
            for (int i = 0; i < errorMsgs.Count; i++)
            {
                msg += (String)errorMsgs[i];
            }
            return msg;
        }

        public String GetAllErrorMsg()
        {
            String message = "This operation has following invalid information: ";
            message = message + "<ul style='list-style:square outside; padding-left:50px;'>";
            for (int i = 0; i < errorMsgs.Count; i++)
            {
                message += "<li>";
                message += (String)errorMsgs[i];
                message += "</li>";
            }
            message += "</ul>";
            return message;
        }

        public String GetShippingErrorMsg()
        {
            String message = "This operation has following invalid shipping information: ";
            message = message + "<ul style='list-style:square outside; padding-left:50px;'>";
            for (int i = 0; i < errorMsgs.Count; i++)
            {
                message += "<li>";
                message += (String)errorMsgs[i];
                message += "</li>";
            }
            message += "</ul>";
            return message;
        }

        public String GetErrorMsg()
        {
            String message = "This operation has following invalid information: ";
            message = message + "<ul style='list-style:square outside; padding-left:50px;'>";
            for (int i = 0; i < errorMsgs.Count; i++)
            {
                message += "<li>";
                message += (String)errorMsgs[i];
                message += "</li>";
            }
            message += "</ul>";
            return message;
        }
    }
}