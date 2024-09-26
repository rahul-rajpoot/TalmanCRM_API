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
                    spApplication.AmChgdate = DateTime.Now;
                    spApplication.AmUpdate = DateTime.Now;
                    spApplication.Status = 1;
                    if (spApplication.createamCrdate != null)
                    {
                        spApplication.AmCrdate = (DateTime)spApplication.createamCrdate;
                    }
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
                    spApplication.AmChgdate = DateTime.Now;
                    spApplication.AmUpdate = DateTime.Now;
                    if (spApplication.createamCrdate != null)
                    {
                        spApplication.AmCrdate = (DateTime)spApplication.createamCrdate;
                    }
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

        public void Delete(int AmRecno)
        {
            GetApplicationRepository().Delete(AmRecno);
        }
        public ApplicationListEnvelope GetDropdownList()
        {
            return GetApplicationRepository().GetDropdownList();
        }
        public ApplicationListEnvelope GetDropdownAppList()
        {
            return GetApplicationRepository().GetDropdownAppList();
        }
        public void onActiveApplication(int AmRecno)
        {
            GetApplicationRepository().onActiveApplication(AmRecno);
        }
        public void onInactiveApplication(int AmRecno)
        {
            GetApplicationRepository().onInactiveApplication(AmRecno);
        }
    }
}
