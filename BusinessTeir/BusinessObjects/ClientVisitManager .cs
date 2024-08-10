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
                    spClientVisit.VsChgdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClientVisit.VsCrdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClientVisit.VsUpdate = Convert.ToDateTime("1900-01-01 00:00:00.000");

                    GetClientVisitRepository().Create(spClientVisit);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Visit it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpClientVisit spClientVisit)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    if (spClientVisit.createvsChgdate != null)
                    {
                        spClientVisit.VsChgdate = (DateTime)spClientVisit.createvsChgdate;
                    }
                    if (spClientVisit.createvsCrdate != null)
                    {
                        spClientVisit.VsCrdate = (DateTime)spClientVisit.createvsCrdate;
                    }
                    if (spClientVisit.createVsUpdate != null)
                    {
                        spClientVisit.VsUpdate = (DateTime)spClientVisit.createVsUpdate;
                    }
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
