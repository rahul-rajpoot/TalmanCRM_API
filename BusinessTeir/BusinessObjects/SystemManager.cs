using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SystemManager : RootManager
    {
        public SystemManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SystemListEnvelope GetListEnvelope(SystemListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SystemListHelper();
            }
            return GetSystemRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpSystemTable spSystemTable)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSystemRepository().Create(spSystemTable);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpSystemTable spSystemTable)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSystemRepository().Update(spSystemTable);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpSystemTable Get(int SyRecno)
        {
            SpSystemTable spSystemTable = GetSystemRepository().Get(SyRecno);          
            return spSystemTable;
        }
    }
}
