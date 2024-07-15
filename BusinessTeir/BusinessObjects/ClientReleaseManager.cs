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
        public void Create(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetClientReleaseRepository().Create(spClientRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Client Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpClientRelease spClientRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetClientReleaseRepository().Update(spClientRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client Release it's dependents in DB: " + e.StackTrace);
                }
            }
        }
       
        public SpClientRelease Get(int crRecno)
        {
            SpClientRelease spClientRelease = GetClientReleaseRepository().Get(crRecno);          
            return spClientRelease;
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
