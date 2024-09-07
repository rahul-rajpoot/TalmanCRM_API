using BusinessTeir.Framework.Utils;
using DAOTeir.ListEnvelopes;
using DAOTeir.ListHelpers;
using EntityModel.Models;
using NodaTime;

namespace BusinessTeir.BusinessObjects
{
    public class EmaiQueManager : RootManager
    {
        public EmaiQueManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public void Create(Emailqueue emailqueue)
        {
          
            emailqueue.CreatedBy = this._signedInUserPrivilege.name;
            GetEmailqueueRepository().Create(emailqueue);
        }

    }
}


