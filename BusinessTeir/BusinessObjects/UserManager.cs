using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class UserManager : RootManager
    {
        public UserManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public UserListEnvelope GetListEnvelope(UserListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new UserListHelper();
            }
            return GetUserRepository().GetListEnvelope(listHelper);
        }
        public UserListEnvelope GetAllList(UserListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new UserListHelper();
            }
            return GetUserRepository().GetAllList(listHelper);
        }
        public void Create(SpUserTable spUser)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetUserRepository().Create(spUser);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpUserTable spUser)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetUserRepository().Update(spUser);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Delete(SpUserTable spUser)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetUserRepository().Delete(spUser);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Delete User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public UserListEnvelope GetDropdownList()
        {
            return GetUserRepository().GetDropdownList();
        }
        public UserListEnvelope GetBudgetTupeList()
        {
            return GetUserRepository().GetBudgetTupeList();
        }
        public SpUserTable Get(int UtRecno)
        {
            SpUserTable spUser = GetUserRepository().Get(UtRecno);          
            return spUser;
        }

        public void Delete(int utRecno)
        {
            throw new NotImplementedException();
        }
    }
}
