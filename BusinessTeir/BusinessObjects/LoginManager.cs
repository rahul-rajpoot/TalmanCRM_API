using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Text;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace BusinessTeir.BusinessObjects
{
    public class LoginManager : RootManager
    {
        public LoginManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }


        public LoginListEnvelope GetListEnvelope(LoginListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new LoginListHelper();
            }
            return GetLoginRepository().GetListEnvelope(listHelper);
        }

        public Login Get(int recNo)
        {
            return GetLoginRepository().Get(recNo);
        }
        public Login GetLoginId(string loginId)
        {
            return GetLoginRepository().GetByLoginId(loginId);
        }
        public void Create(Login login)
        {
            GetLoginRepository().Create(login);
        }

        public void Update(Login login)
        {
            GetLoginRepository().Update(login);
        }
        public List<Login> GetUserList()
        {
            return GetLoginRepository().GetUserList();
        }
    }
}
