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
                    spStaff.SfChgdate = DateTime.Now;
                    spStaff.SfCrdate = DateTime.Now;
                    spStaff.SfBrthday = Convert.ToDateTime("1899-12-30 00:00:00.000");
                    //if (spStaff.createSfBrthday != null)
                    //{
                    //    spStaff.SfBrthday = (DateTime)spStaff.createSfBrthday;
                    //}
                    if (spStaff.createSfStdate != null)
                    {
                        spStaff.SfStdate = (DateTime)spStaff.createSfStdate;
                    }
                    if (spStaff.createSfEndate != null)
                    {
                        spStaff.SfEndate = (DateTime)spStaff.createSfEndate;
                    }
                    else { spStaff.SfEndate = Convert.ToDateTime("1899-12-30 00:00:00.000"); }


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
                    spStaff.SfChgdate = DateTime.Now;
                    spStaff.SfUpdate = DateTime.Now;
                    if (spStaff.createSfCrdate != null)
                    {
                        spStaff.SfCrdate = (DateTime)spStaff.createSfCrdate;
                    }
                    if (spStaff.createSfBrthday != null)
                    {
                        spStaff.SfBrthday = (DateTime)spStaff.createSfBrthday;
                    }
                    if (spStaff.createSfStdate != null)
                    {
                        spStaff.SfStdate = (DateTime)spStaff.createSfStdate;
                    }
                    if (spStaff.createSfEndate != null)
                    {
                        spStaff.SfEndate = (DateTime)spStaff.createSfEndate;
                    }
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
        public StaffListEnvelope GetDropdownList()
        {
            return GetStaffRepository().GetDropdownList();
        }
        public void Delete(int SfRecno)
        {
            GetStaffRepository().Delete(SfRecno);
        }
        public void UpdateStatus(int id, int status)
        {
            GetStaffRepository().UpdateStatus(id, status);
        }
        public string CheckCodeEmail(string code, string email)
        {
            return GetStaffRepository().CheckCodeEmail(code, email);
        }
        public string CheckEmail(int recno,string email)
        {
            return GetStaffRepository().CheckEmail(recno,email);
        }
    }
}
