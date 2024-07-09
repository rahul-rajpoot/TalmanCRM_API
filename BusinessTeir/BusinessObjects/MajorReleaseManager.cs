using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class MajorReleaseManager : RootManager
    {
        public MajorReleaseManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public MajorReleaseListEnvelope GetListEnvelope(MajorReleaseListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new MajorReleaseListHelper();
            }
            return GetMajorReleaseRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpMajorRelease spMajorRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetMajorReleaseRepository().Create(spMajorRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpMajorRelease spMajorRelease)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetMajorReleaseRepository().Update(spMajorRelease);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Aplication it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpMajorRelease Get(int MrRecno)
        {
            SpMajorRelease spMajorRelease = GetMajorReleaseRepository().Get(MrRecno);
            return spMajorRelease;
        }
    }
}
