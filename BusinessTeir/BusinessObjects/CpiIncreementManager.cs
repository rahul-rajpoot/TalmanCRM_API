using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class CpiIncreementManager : RootManager
    {
        public CpiIncreementManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public CpiIncreementListEnvelope GetListEnvelope(CpiIncreementListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new CpiIncreementListHelper();
            }
            return GetCpiIncreementRepository().GetListEnvelope(listHelper);
        }
        public CpiIncreementListEnvelope GetAllList(CpiIncreementListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new CpiIncreementListHelper();
            }
            return GetCpiIncreementRepository().GetAllList(listHelper);
        }
        public void Create(CpiIncreement cpiIncreement)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetCpiIncreementRepository().Create(cpiIncreement);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating CpiIncreement it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(CpiIncreement cpiIncreement)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetCpiIncreementRepository().Update(cpiIncreement);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update CpiIncreement it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Delete(int RecNo)
        {
            GetCpiIncreementRepository().Delete(RecNo);
        }
      /*  public UserListEnvelope GetDropdownList()
        {
            return GetUserRepository().GetDropdownList();
        }
        public UserListEnvelope GetBudgetTupeList()
        {
            return GetUserRepository().GetBudgetTupeList();
        }*/
        public CpiIncreement Get(int Recno)
        {
            CpiIncreement cpiIncreement = GetCpiIncreementRepository().Get(Recno);
            return cpiIncreement;
        }      
    }
}
