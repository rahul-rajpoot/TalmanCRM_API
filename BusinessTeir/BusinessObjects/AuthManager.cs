using BusinessTeir.Framework.Utils;
using EntityModel.Models;
//using Microsoft.Reporting.Map.WebForms.BingMaps;
using System;
using System.Collections.Generic;

namespace BusinessTeir.BusinessObjects
{
    public class AuthManager : RootManager
    {
        public AuthManager()
        {

        }

        public SpStaff GetAuthToken(string loginId, string password)
        {
            SpStaff login = GetStaffRepository().GetLogin(loginId, password);
            if (login == null|| !login.Password.Equals(password)) return null;
            return login;
        }

        public SpStaff GetByAuthToken(string authToken)
        {
            SpStaff login = GetStaffRepository().GetByAuthToken(authToken);
            return login;
        }

        public string ResetAuthToken(long Recno)
        {
            string authToken = Guid.NewGuid().ToString();
            GetStaffRepository().UpdateAuthToken(Recno, authToken);
            return authToken;
        }
    }
}
