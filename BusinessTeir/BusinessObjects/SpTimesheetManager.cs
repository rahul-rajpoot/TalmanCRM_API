using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class SpTimesheetManager : RootManager
    {
        public SpTimesheetManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SpTimesheetListEnvelope GetListEnvelope(SpTimesheetListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SpTimesheetListHelper();
            }
            return GetSpTimesheetRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpTimesheet spTimesheet)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSpTimesheetRepository().Create(spTimesheet);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating TimeSheet it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpTimesheet spTimesheet)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSpTimesheetRepository().Update(spTimesheet);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Staff it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpTimesheet Get(int SfRecno)
        {
            SpTimesheet spTimesheet = GetSpTimesheetRepository().Get(SfRecno);          
            return spTimesheet;
        }
        public List<SpTimesheet> GetListBySrNo(int srNo)
        {
           List<SpTimesheet> spTimesheetList = GetSpTimesheetRepository().GetListBySrNo(srNo);
            foreach(var spTimesheet in spTimesheetList)
            {
                if (spTimesheet.TsSfrecno!=null)
                {

                }
            }
            return spTimesheetList;
        }
    }
}
