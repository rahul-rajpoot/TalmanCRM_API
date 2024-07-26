using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SrbudgetHourManager : RootManager
    {
        public SrbudgetHourManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SrbudgetHourListEnvelope GetListEnvelope(SrbudgetHourListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SrbudgetHourListHelper();
            }
            return GetSrbudgetHourRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpSrbudgetHour spSrbudgetHour)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSrbudgetHourRepository().Create(spSrbudgetHour);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating BudgetHour it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpSrbudgetHour spSrbudgetHour)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSrbudgetHourRepository().Update(spSrbudgetHour);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update BudgetHour it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpSrbudgetHour Get(int ctRec)
        {
            SpSrbudgetHour spSrbudgetHour = GetSrbudgetHourRepository().Get(ctRec);          
            return spSrbudgetHour;
        }
        public List<SpSrbudgetHour> GetSrbudgetHourbySrNo(int srRecno)
        {
            List<SpSrbudgetHour> spSpSrbudgetHourList = GetSrbudgetHourRepository().GetListBySrNo(srRecno);
            /*foreach (SpSrbudgetHour spSrbudgetHour in spSpSrbudgetHourList)
            {
                if (spSrbudgetHour != null)
                {
                    SpModification spModification = GetSpModificationRepository().GetByMoNo(spModSrLink.MsMono);
                    if (spModification != null)
                    {
                        spModSrLink.ModName = spModification.MoGendesc;
                    }
                    SpStaff spStaff = GetStaffRepository().Get(spModification.MoAsgsfrn);
                    if (spStaff != null)
                    {
                        spModSrLink.assign = spStaff.SfNo;
                    }
                    SpSoftwareMaster spSoftwareMaster = GetSoftwareMasterRepository().Get(spModification.MoSmrecno);
                    if (spSoftwareMaster != null)
                    {
                        spModSrLink.program = spSoftwareMaster.SmInname;
                    }
                }
            }*/
            return spSpSrbudgetHourList;
        }
    }
}
