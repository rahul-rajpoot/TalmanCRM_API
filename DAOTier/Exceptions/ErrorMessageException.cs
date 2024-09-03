using System;
using System.Collections.Generic;

namespace DAOTier.Exceptions
{
    public class ErrorMessageException : SystemException
    {
        public bool success { get; set; }
        public bool errors { get; set; }
        public int level { get; set; }
        public String errorMsg { get; set; }
        public String setMessage { get; set; }
        public String fileName { get; set; }
        public byte[] body { get; set; }

        public ErrorMessageException()
        {
        }

        public ErrorMessageException(String errorMsg)
        {
            this.errors = true;
            this.success = false;
            this.level = 700;
            this.errorMsg = errorMsg;
        }

        public ErrorMessageException(bool success, String errorMsg)
        {
            this.errors = !success;
            this.success = success;
            this.level = 700;
            this.errorMsg = errorMsg;
        }

        public ErrorMessageException(List<String> errorMsgList)
        {
            this.errors = true;
            this.success = false;
            this.level = 700;
            foreach (string msg in errorMsgList)
            {
                this.errorMsg += String.IsNullOrEmpty(this.errorMsg) ? "" : "\n";
                this.errorMsg += msg;
            }
        }

        public ErrorMessageException(bool success, List<String> errorMsgList)
        {
            this.errors = !success;
            this.success = success;
            this.level = 700;
            foreach (string msg in errorMsgList)
            {
                this.errorMsg += String.IsNullOrEmpty(this.errorMsg) ? "" : "\n";
                this.errorMsg += msg;
            }
        }

        public ErrorMessageException(int level, String errorMsg)
        {
            this.errors = true;
            this.success = false;
            this.level = level;
            this.errorMsg = errorMsg;
        }
    }
}