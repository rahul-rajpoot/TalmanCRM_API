using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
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
        public ErrorMessageException Create(SpApplication spApplication)
        {
            ErrorMessageException response = new ErrorMessageException();

            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var appCode = GetApplicationRepository().GetByCode(spApplication.AmCode);
                    if (appCode == null)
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
                        response.success = true;
                    }
                    else
                    {
                        response.success = false;
                        response.errorMsg = "Application Code "+ spApplication.AmCode + "  is Already Exists. ";
                    }
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    response.success = false;
                    response.errorMsg = e.Message;
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
            return response;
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
