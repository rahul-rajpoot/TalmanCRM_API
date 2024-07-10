using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SpClientReleaseManager : RootManager
    {
        public SpClientReleaseManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ClientReleaseListEnvelope GetListEnvelope(ClientReleaseListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientReleaseListHelper();
            }
            return GetClientReleaseRepository().GetListEnvelope(listHelper);
        }
       /* public void Create(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spClientRelease.CtCrlogin = this._signedInUserPrivilege.loginId;
                    spClientRelease.CtCrdate = DateTime.Now;
                    spClientRelease.CtUpdate = DateTime.Now;
                    spClientRelease.CtBirthdt = DateTime.Now;
                    spClientRelease.CtChgdate = DateTime.Now;
                    spClientRelease.CtCnfrmdt = DateTime.Now;
                    GetClientReleaseRepository().Create(spClientRelease);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Contact it's dependents in DB: " + e.StackTrace);
                }
            }
        }*/
       /* public void Update(SpContact spContact)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spContact.CtCrdate = (DateTime)spContact.createCtCrdate;
                    spContact.CtUpdate = (DateTime)spContact.createCtUpdate;
                    spContact.CtBirthdt = (DateTime)spContact.createCtBirthdt;
                    spContact.CtChgdate = (DateTime)spContact.createCtChgdate;
                    spContact.CtCnfrmdt = (DateTime)spContact.createCtCnfrmdt;
                    GetContactRepository().Update(spContact);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Contact it's dependents in DB: " + e.StackTrace);
                }
            }
        }*/
        public SpContact Get(int ctRec)
        {
            SpContact spContact = GetContactRepository().Get(ctRec);          
            return spContact;
        }
       /* public List<SpContact> GetDetailByCtCuRecno(int ctCurecno)
        {
            return GetContactRepository().GetDetailByCtCuRecno(ctCurecno);
        }

        public List<SpContact> GetDropdownList()
        {
            return GetContactRepository().GetDropdownList();
        }
        public void Delete(int ctRecno)
        {
            GetContactRepository().Delete(ctRecno);
        }*/
    }
}
