using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ClientVisitManager : RootManager
    {
        public ClientVisitManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ClientVisitListEnvelope GetListEnvelope(ClientVisitListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientVisitListHelper();
            }
            return GetClientVisitRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpClientVisit spClientVisit)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetClientVisitRepository().Create(spClientVisit);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpClientVisit spClientVisit)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetClientVisitRepository().Update(spClientVisit);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpClientVisit Get(int MrRecno)
        {
            SpClientVisit spClientVisit = GetClientVisitRepository().Get(MrRecno);
            return spClientVisit;
        }
    }
}
