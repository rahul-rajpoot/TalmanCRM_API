using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SpContactsManager : RootManager
    {
        public SpContactsManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ContactListEnvelope GetListEnvelope(ContactListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ContactListHelper();
            }
            return GetContactRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpContact spContact)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetContactRepository().Create(spContact);                    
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
                    GetContactRepository().Update(spContact);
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
            SpContact spContact = GetContactRepository().Get(ctRec);          
            return spContact;
        }
        public List<SpContact> GetDetailByCtCuRecno(int ctCurecno)
        {
            return GetContactRepository().GetDetailByCtCuRecno(ctCurecno);
        }
    }
}
