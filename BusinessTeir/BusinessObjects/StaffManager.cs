using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Net.Mail;
using System.Net;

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
                    spStaff.Status = 1;
                    if (spStaff.createSfStdate != null)
                    {
                        spStaff.SfStdate = (DateTime)spStaff.createSfStdate;
                    }
                    if (spStaff.createSfEndate != null)
                    {
                        spStaff.SfEndate = (DateTime)spStaff.createSfEndate;
                    }
                    else { spStaff.SfEndate = Convert.ToDateTime("1899-12-30 00:00:00.000"); }
                    int passwordLength = 8; // Set the desired length for the password
                    string password = PasswordGenerator.GeneratePassword(passwordLength);
                    spStaff.Password = password;
                    var staff = GetStaffRepository().Create(spStaff);

                    Emailqueue emailqueue = new Emailqueue();
                    SpStaff spStaffs = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == staff.SfRecno);
                    if (spStaffs != null)
                    {
                        emailqueue.FromEmail = _signedInUserPrivilege.loginId;
                        emailqueue.ToEmail = spStaff.SfEmail;
                        emailqueue.CreatedBy = Convert.ToString(spStaffs.SfRecno);
                        emailqueue.Body = "User Password is " + password;
                        emailqueue.QueueTime = DateTime.Now;
                        emailqueue.SentTime = DateTime.Now;
                        emailqueue.Status = 0;
                    }
                    GetEmailqueueRepository().Create(emailqueue);
                    Login createLogin = new Login()
                    {
                        RecNo = 0,
                        LoginId = spStaff.SfEmail,
                        Password = password,
                        UserType = "S",
                        Name = spStaff.SfName,
                        AuthToken = Guid.NewGuid().ToString(),
                    };
                    Login login = GetLoginRepository().Create(createLogin);

                    LoginRole loginOwner = new LoginRole()
                    {
                        RecNo = 0,
                        LoginId = (int)login.RecNo,
                        EntityRecNo = spStaff.SfRecno,
                    };
                    GetLoginRoleRepository().Create(loginOwner);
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
        public string CheckEmail(int recno, string email)
        {

            return GetStaffRepository().CheckEmail(recno, email);
        }

        public void ResetPassword(int recno)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    int passwordLength = 8; // Set the desired length for the password
                    string password = PasswordGenerator.GeneratePassword(passwordLength);
                    GetStaffRepository().ResetPassword(recno, password);
                    Emailqueue emailqueue = new Emailqueue();
                    SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == recno);
                    if (spStaff != null)
                    {
                        emailqueue.FromEmail = _signedInUserPrivilege.loginId;
                        emailqueue.ToEmail = spStaff.SfEmail;
                        emailqueue.CreatedBy = Convert.ToString(recno);
                        emailqueue.Body = "User Password is " + password;
                        emailqueue.QueueTime = DateTime.Now;
                        emailqueue.SentTime = DateTime.Now;
                        emailqueue.Status = 0;
                    }
                    GetEmailqueueRepository().Create(emailqueue);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while reset password it's dependents in DB: " + e.StackTrace);
                }
            }

        }
        public StaffListEnvelope FullList(StaffListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new StaffListHelper();
            }
            return GetStaffRepository().FullList(listHelper);
        }
        public void changePassword(string newPassword)
        {
            Login login =GetLoginRepository().GetByLoginId(this._signedInUserPrivilege.loginId);
            if (login != null)
            {
                login.Password = newPassword;
                GetLoginRepository().Update(login);
            }
        }

    }
}
