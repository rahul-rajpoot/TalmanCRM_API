using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class StaffManager : RootManager
    {
        public StaffManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public StaffListEnvelope GetListEnvelope(StaffListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new StaffListHelper();
            }
            return GetStaffRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpStaff spStaff)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetStaffRepository().Create(spStaff);                    
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Staff it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpStaff spStaff)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetStaffRepository().Update(spStaff);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Staff it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpStaff Get(int SfRecno)
        {
            SpStaff spStaff = GetStaffRepository().Get(SfRecno);          
            return spStaff;
        }
    }
}
