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

        public Login GetAuthToken(string loginId, string password)
        {
            Login login = GetLoginRepository().GetLogin(loginId, password);
            if (login == null|| !login.Password.Equals(password)) return null;
            return login;
        }

        public Login GetByAuthToken(string authToken)
        {
            Login login = GetLoginRepository().GetByAuthToken(authToken);
            return login;
        }
        public LoginRole GetLoginRole(int? loginId)
        {
            LoginRole loginRole = GetLoginRoleRepository().GetByLoginid(loginId);
            return loginRole;
        }
        public string ResetAuthToken(long Recno)
        {
            string authToken = Guid.NewGuid().ToString();
            GetLoginRepository().UpdateAuthToken(Recno, authToken);
            return authToken;
        }
        public LoginRole createLoginRole(Login login)
        {
            SpStaff staff = GetStaffRepository().GetByLoginEmail(login.LoginId);

            LoginRole loginRole = new LoginRole()
            {
                LoginId = (int)login.RecNo,
                EntityRecNo = staff.SfRecno,
                RecNo = 0
            };
            return GetLoginRoleRepository().Create(loginRole);
        }
    }
}
