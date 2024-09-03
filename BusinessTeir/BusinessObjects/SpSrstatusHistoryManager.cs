using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SpSrstatusHistoryManager : RootManager
    {
        public SpSrstatusHistoryManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SpSrstatusHistoryListEnvelope GetListEnvelope(SpSrstatusHistoryListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SpSrstatusHistoryListHelper();
            }
            return GetSpSrstatusHistoryRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpSrstatusHistory spSrstatusHistory)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSpSrstatusHistoryRepository().Create(spSrstatusHistory);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating ModStatusHistory it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpSrstatusHistory SpSrstatusHistory)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSpSrstatusHistoryRepository().Update(SpSrstatusHistory);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpSrstatusHistory Get(int ShRecno)
        {
            SpSrstatusHistory SpSrstatusHistory = GetSpSrstatusHistoryRepository().Get(ShRecno);
            return SpSrstatusHistory;
        }

        public List<SpSrstatusHistory> getHistoryListbySRRecno(int srRecno)
        {
            return GetSpSrstatusHistoryRepository().getHistoryListbySRRecno(srRecno);
        }
    }
}
