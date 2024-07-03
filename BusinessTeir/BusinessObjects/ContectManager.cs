using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SpContectsManager : RootManager
    {
        public SpContectsManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ContactListEnvelope GetListEnvelope(ContactListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ContactListHelper();
            }
            return GetContectRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpContact spContact)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetContectRepository().Create(spContact);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Contact it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpContact spContact)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetContectRepository().Update(spContact);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Contact it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpContact Get(int ctRec)
        {
            SpContact spContact = GetContectRepository().Get(ctRec);          
            return spContact;
        }
    }
}
