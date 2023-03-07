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
            if (login == null || !login.Password.Equals(password)) return null;
            return login;
        }



        //public Login GetDepotLoginAuthToken(Guid organisationId, string password)
        //{
        //    Login login = GetLoginRepository().Get(organisationId);
        //    if (login == null || !login.Password.Equals(password)) return null;
        //    List<LoginRole> roles = GetLoginRepository().GetRoles(organisationId);
        //    var role = roles.FirstOrDefault(x => x.RoleName.Equals("ROLE_STOREPERSON"));
        //    if (role == null) return null;
        //    return login;
        //}

        //public Login GetDriverLoginAuthToken(Guid organisationId, string password)
        //{
        //    Login login = GetLoginRepository().Get(organisationId);
        //    if (login == null || !login.Password.Equals(password)) return null;
        //    List<LoginRole> roles = GetLoginRepository().GetRoles(organisationId);
        //    var role = roles.FirstOrDefault(x => x.RoleName.Equals("ROLE_MOBILE_USER"));
        //    if (role == null) return null;
        //    return login;
        //}

        public Login GetByAuthToken(string authToken)
        {
            Login login = GetLoginRepository().GetByAuthToken(authToken);
            return login;
        }

        public string ResetAuthToken(int Recno)
        {
            string authToken = Guid.NewGuid().ToString();
            GetLoginRepository().UpdateAuthToken(Recno, authToken);
            return authToken;
        }
    }
}
