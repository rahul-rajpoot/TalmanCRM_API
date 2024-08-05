using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class CpiIncrementManager : RootManager
    {
        public CpiIncrementManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public CpiIncrementListEnvelope GetListEnvelope(CpiIncrementListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new CpiIncrementListHelper();
            }
            return GetCpiIncreementRepository().GetListEnvelope(listHelper);
        }
        public CpiIncrementListEnvelope GetAllList(CpiIncrementListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new CpiIncrementListHelper();
            }
            return GetCpiIncreementRepository().GetAllList(listHelper);
        }
        public void Create(CpiIncrement cpiIncreement)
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
                    throw new Exception("Problem while creating CpiIncrement it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(CpiIncrement cpiIncreement)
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
                    throw new Exception("Problem while Update CpiIncrement it's dependents in DB: " + e.StackTrace);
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
        public CpiIncrement Get(int Recno)
        {
            CpiIncrement cpiIncreement = GetCpiIncreementRepository().Get(Recno);
            return cpiIncreement;
        }      
    }
}
