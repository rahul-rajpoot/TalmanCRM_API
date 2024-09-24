using System;
using System.Collections.Generic;
using System.Text;

namespace EntityModel.Models
{
    public class LoginResponseModel
    {
        public bool success { get; set; }
        public string errorMessage { get; set; }
        public AuthDetails authDetails { get; set; }

        public LoginResponseModel(bool success, string errorMessage, AuthDetails authDetails = null)
        {
            this.success = success;
            this.errorMessage = errorMessage;
            this.authDetails = authDetails;
        }
    }
    public class AuthDetails
    {
        public long recno { get; set; }
        public string loginId { get; set; }
        public string password { get; set; }
        public string name { get; set; }
        public string authToken { get; set; }
        //public int securityrole { get; set; }
        public string email { get; set; }
        public int status { get; set; }
        public string role { get; set; }
        public int loginRecno { get; set; }
        public byte[]? UserImage { get; set; }

    }
}
