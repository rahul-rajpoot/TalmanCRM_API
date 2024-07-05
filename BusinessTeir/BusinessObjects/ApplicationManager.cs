using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ApplicationManager : RootManager
    {
        public ApplicationManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ApplicationListEnvelope GetListEnvelope(ApplicationListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ApplicationListHelper();
            }
            return GetApplicationRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpApplication spApplication)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetApplicationRepository().Create(spApplication);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpApplication spApplication)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetApplicationRepository().Update(spApplication);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpApplication Get(int AmRecno)
        {
            SpApplication spApplication = GetApplicationRepository().Get(AmRecno);          
            return spApplication;
        }
    }
}
