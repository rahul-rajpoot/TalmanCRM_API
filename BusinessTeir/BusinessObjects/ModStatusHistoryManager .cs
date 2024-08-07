using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ModStatusHistoryManager : RootManager
    {
        public ModStatusHistoryManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ModStatusHistoryListEnvelope GetListEnvelope(ModStatusHistoryListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ModStatusHistoryListHelper();
            }
            return GetModStatusHistoryRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpModStatusHistory spModStatusHistory)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetModStatusHistoryRepository().Create(spModStatusHistory);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating ModStatusHistory it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpModStatusHistory spModStatusHistory)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetModStatusHistoryRepository().Update(spModStatusHistory);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpModStatusHistory Get(int ShRecno)
        {
            SpModStatusHistory spModStatusHistory = GetModStatusHistoryRepository().Get(ShRecno);
            return spModStatusHistory;
        }

        public List<SpModStatusHistory> getHistoryListbyMoRecno(int moRecno)
        {
            return GetModStatusHistoryRepository().getHistoryListbyMoRecno(moRecno);
        }
    }
}
