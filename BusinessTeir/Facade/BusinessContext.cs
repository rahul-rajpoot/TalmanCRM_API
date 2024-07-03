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
        public SupportRequestsManager GetSupportRequestsManager()
        {
            return new SupportRequestsManager(this._signedInUserPrivilege);
        }
        public SpContectsManager GetSpContectsManager()
        {
            return new SpContectsManager(this._signedInUserPrivilege);
        }
    }
}
