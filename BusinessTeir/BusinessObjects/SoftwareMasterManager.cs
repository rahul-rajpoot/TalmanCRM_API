using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SoftwareMasterManager : RootManager
    {
        public SoftwareMasterManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SoftwareMasterListEnvelope GetListEnvelope(SoftwareMasterListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SoftwareMasterListHelper();
            }
            return GetSoftwareMasterRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpSoftwareMaster spSoftwareMaster)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSoftwareMasterRepository().Create(spSoftwareMaster);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpSoftwareMaster spSoftwareMaster)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSoftwareMasterRepository().Update(spSoftwareMaster);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpSoftwareMaster Get(int SmRecno)
        {
            SpSoftwareMaster spSoftwareMaster = GetSoftwareMasterRepository().Get(SmRecno);
            return spSoftwareMaster;
        }
    }
}
