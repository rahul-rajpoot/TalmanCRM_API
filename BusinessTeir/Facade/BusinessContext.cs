using BusinessTeir.BusinessObjects;
using BusinessTeir.Framework.Utils;
using System;

namespace Business.Facade
{
    public class BusinessContext
    {
        private SignedInUserPrivilege _signedInUserPrivilege;
        public BusinessContext(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public LoginManager GetLoginManager()
        {
            return new LoginManager(this._signedInUserPrivilege);
        }
        //public SupportIssueActivityManager GetSupportIssueActivityManager()
        //{
        //    return new SupportIssueActivityManager(this._signedInUserPrivilege);
        //}

    }
}
