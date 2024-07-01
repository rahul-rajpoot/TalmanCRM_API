using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SupportRequestsManager : RootManager
    {
        public SupportRequestsManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SupportRequestsListEnvelope GetListEnvelope(SupportRequestsListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SupportRequestsListHelper();
            }
            return GetSupportRequestsRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpSupportRequest spSupportRequest)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSupportRequestsRepository().Create(spSupportRequest);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Support Requests it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpSupportRequest spSupportRequest)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSupportRequestsRepository().Update(spSupportRequest);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Support Requests it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpSupportRequest Get(string SrNo)
        {
            SpSupportRequest spSupportRequest = GetSupportRequestsRepository().Get(SrNo);          
            return spSupportRequest;
        }
    }
}
