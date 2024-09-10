using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using static iTextSharp.text.pdf.AcroFields;
using NodaTime;
using NPOI.XWPF.UserModel;


namespace BusinessTeir.BusinessObjects
{
    public class SupportRequestsManager : RootManager
    {
        public SupportRequestsManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public SupportRequestsListEnvelope GetListEnvelope(SupportRequestsListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SupportRequestsListHelper();
            }
            if (this._signedInUserPrivilege.userType.ToString() == "C")
            {
                SpClient client = this.GetClientRepository().GetByCuRecno(this._signedInUserPrivilege.recno);
                if (client != null)
                {
                    listHelper.SrCurecno = client.CuRecno;
                }
            }
            return GetSupportRequestsRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpSupportRequest spSupportRequest)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spSupportRequest.SrIndate = DateTime.Now;
                    spSupportRequest.SrDateupd = DateTime.Now;
                    spSupportRequest.SrDepdate = DateTime.Now;
                    spSupportRequest.SrInvdate = DateTime.Now;
                    spSupportRequest.SrCrdate = DateTime.Now;
                    spSupportRequest.SrChgdate = DateTime.Now;
                    spSupportRequest.SrOutdate = DateTime.Now;
                    spSupportRequest.SrReqdate = DateTime.Now;
                    spSupportRequest.SrEdelvd = DateTime.Now;
                    spSupportRequest.SrLogsfrn = this._signedInUserPrivilege.recno;
                    if (spSupportRequest.createSrNactd != null)
                    {
                        spSupportRequest.SrNactd = (DateTime)spSupportRequest.createSrNactd;
                    }
                    spSupportRequest.SrInvno = "        ";
                    spSupportRequest.SrNo = " ";

                    if (spSupportRequest.SrCreateSR == true)
                    {

                        string query = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={1} , action_at =  SYSDATETIME()  WHERE id = {0}", spSupportRequest.StagingId, spSupportRequest.StagingStatus);
                        this._ctx.Database.ExecuteSqlRaw(query);

                    }
                    var supportRequests = GetSupportRequestsRepository().Create(spSupportRequest);
                    supportRequests.SrNo = supportRequests.SrRecno.ToString();

                    GetSupportRequestsRepository().Update(supportRequests);

                    SpClient spClient = GetClientRepository().GetByRecNo(supportRequests.SrCurecno);
                    SpStaff spStaff = GetStaffRepository().Get(this._signedInUserPrivilege.recno);
                    // SpContact spContact = GetContactRepository().Get(supportRequests.SrContact);


                    Emailqueue emailqueue = new Emailqueue();

                    //emailqueue.CreatedBy = this._signedInUserPrivilege.recno.ToString();
                    emailqueue.FromEmail = "tcc@talman.com.au"; ;
                    emailqueue.ToEmail = null;
                    emailqueue.CcEmail = null;
                    emailqueue.BccEmail = null;
                    emailqueue.Subject = supportRequests.SrGendesc;
                    emailqueue.LastUpdated = DateTime.Now;


                    GetEmailqueueRepository().Create(emailqueue);


                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Support Requests it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpSupportRequest spSupportRequest)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    if (spSupportRequest.createSrIndate != null)
                    {
                        spSupportRequest.SrIndate = (DateTime)spSupportRequest.createSrIndate;
                    }
                    if (spSupportRequest.createSrDateupd != null)
                    {
                        spSupportRequest.SrDateupd = (DateTime)spSupportRequest.createSrDateupd;
                    }
                    if (spSupportRequest.createSrDepdate != null)
                    {
                        spSupportRequest.SrDepdate = (DateTime)spSupportRequest.createSrDepdate;
                    }
                    if (spSupportRequest.createSrInvdate != null)
                    {
                        spSupportRequest.SrInvdate = (DateTime)spSupportRequest.createSrInvdate;
                    }
                    if (spSupportRequest.createSrOutdate != null)
                    {
                        spSupportRequest.SrOutdate = (DateTime)spSupportRequest.createSrOutdate;
                    }
                    if (spSupportRequest.createSrReqdate != null)
                    {
                        spSupportRequest.SrReqdate = (DateTime)spSupportRequest.createSrReqdate;
                    }
                    if (spSupportRequest.createSrEdelvd != null)
                    {
                        spSupportRequest.SrEdelvd = (DateTime)spSupportRequest.createSrEdelvd;
                    }
                    if (spSupportRequest.createSrCrdate != null)
                    {
                        spSupportRequest.SrCrdate = (DateTime)spSupportRequest.createSrCrdate;
                    }
                    if (spSupportRequest.createSrUpdate != null)
                    {
                        spSupportRequest.SrUpdate = (DateTime)spSupportRequest.createSrUpdate;
                    }
                    if (spSupportRequest.createSrNactd != null)
                    {
                        spSupportRequest.SrNactd = (DateTime)spSupportRequest.createSrNactd;
                    }
                    if (spSupportRequest.createSrChgdate != null)
                    {
                        spSupportRequest.SrChgdate = (DateTime)spSupportRequest.createSrChgdate;
                    }
                    if (spSupportRequest.SrInvno == null) { spSupportRequest.SrInvno = "        "; }
                    spSupportRequest.SrUpsfrn = this._signedInUserPrivilege.recno;
                    if (spSupportRequest.SrBugfix == null) { spSupportRequest.SrBugfix = "        "; }
                    GetSupportRequestsRepository().Update(spSupportRequest);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Support Requests it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public SpSupportRequest Get(string SrNo)
        {
            SpSupportRequest spSupportRequest = GetSupportRequestsRepository().Get(SrNo);
            if (spSupportRequest != null && spSupportRequest.SrCurecno > 0)
            {
                SpClient client = GetClientRepository().GetByCuRecno(spSupportRequest.SrCurecno);
                if (client != null)
                {
                    spSupportRequest.clientCuNo = client.CuNo;
                }
                SpStaff spStaff = GetStaffRepository().Get(spSupportRequest.SrAsgsfrn);
                if (spStaff != null)
                {
                    spSupportRequest.loggedBy = spStaff.SfNo;
                }
                SpStaff spStaffTo = GetStaffRepository().Get(spSupportRequest.SrLogsfrn);
                if (spStaffTo != null)
                {
                    spSupportRequest.assingTo = spStaffTo.SfNo;
                }
            }
            return spSupportRequest;
        }
        public SpSupportRequest saveDescription(SpSupportRequest spSupportRequest)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var supportRequest = GetSupportRequestsRepository().GetbySrRecno(spSupportRequest.SrRecno);
                    if (supportRequest != null)
                    {
                        supportRequest.SrDescription = spSupportRequest.SrDescription;
                    }
                    GetSupportRequestsRepository().Update(supportRequest);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Support Requests it's dependents in DB: " + e.StackTrace);
                }
                return spSupportRequest;
            }
        }
        public List<SpSupportRequest> GetAllList()
        {
            List<SpSupportRequest> allList = GetSupportRequestsRepository().GetAllList();
            return allList;
        }
        public SupportRequestsListEnvelope GetAllList(SupportRequestsListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SupportRequestsListHelper();
            }
            return GetSupportRequestsRepository().GetAllList(listHelper);
        }
        public SupportRequestsListEnvelope GetSRListForDashbord(SupportRequestsListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SupportRequestsListHelper();
            }
            listHelper.SrLogsfrn = this._signedInUserPrivilege.recno;
            return GetSupportRequestsRepository().GetSRListForDashbord(listHelper);
        }

        //public void Create(Emailqueue emailqueue)
        //{
        //    emailqueue.CreatedBy = this._signedInUserPrivilege.name;
        //    emailqueue.CcEmail = emailqueue.CcEmail;
        //    emailqueue.BccEmail = emailqueue.BccEmail;
        //    emailqueue.Subject = emailqueue.Subject;
        //    emailqueue.Subject = emailqueue.Subject;
        //    emailqueue.ReplyTo = emailqueue.ReplyTo;
        //    emailqueue.FromEmail = emailqueue.FromEmail;
        //    emailqueue.ToEmail = emailqueue.ToEmail;

        //    GetEmailqueueRepository().Create(emailqueue);
        //}
        public void changeStatusOutstand(string srRecno)
        {
            GetSupportRequestsRepository().changeStatusOutstand(srRecno);
        }

        public void changeStatusApprove(string srRecno)
        {
            GetSupportRequestsRepository().changeStatusApprove(srRecno);
        }
        public void changeStatusComplete(string srRecno)
        {
            GetSupportRequestsRepository().changeStatusComplete(srRecno);
        }

        public void changeStatusModLogged(string srRecno)
        {
            GetSupportRequestsRepository().changeStatusModLogged(srRecno);
        }

        public void changeStatusModApproved(string srRecno)
        {
            GetSupportRequestsRepository().changeStatusModApproved(srRecno);
        }

        public void changeStatusModCompleted(string srRecno)
        {
            GetSupportRequestsRepository().changeStatusModCompleted(srRecno);
        }

        public void changeStatusInfo(string srRecno)
        {
            GetSupportRequestsRepository().changeStatusInfo(srRecno);
        }

    }
}
