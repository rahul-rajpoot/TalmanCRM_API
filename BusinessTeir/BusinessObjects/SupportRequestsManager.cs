using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using DAOTier.Exceptions;
using Newtonsoft.Json.Linq;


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
                    spSupportRequest.SrDepdate = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spSupportRequest.SrInvdate = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spSupportRequest.SrCrdate = DateTime.Now;
                    spSupportRequest.SrChgdate = DateTime.Now;
                    spSupportRequest.SrOutdate = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spSupportRequest.SrReqdate = DateTime.Now;
                    spSupportRequest.SrEdelvd = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    spSupportRequest.SrLogsfrn = this._signedInUserPrivilege.recno;
                    if (spSupportRequest.createSrNactd != null)
                    {
                        spSupportRequest.SrNactd = (DateTime)spSupportRequest.createSrNactd;
                    }
                    if (spSupportRequest.ModAwaitingStatusFlag == true)
                    {
                        spSupportRequest.SrStat = "AWT MO ACT";
                    }
                    spSupportRequest.SrNo = "-";
                    if (spSupportRequest.SrCreateSR == true)
                    {
                        string query = string.Format("UPDATE [dbo].[StagingSupportEmail] SET status ={1} , action_at =  SYSDATETIME()  WHERE id = {0}", spSupportRequest.StagingId, spSupportRequest.StagingStatus);
                        this._ctx.Database.ExecuteSqlRaw(query);
                    }
                    var supportRequests = GetSupportRequestsRepository().Create(spSupportRequest);
                    supportRequests.SrNo = supportRequests.SrRecno.ToString();
                    GetSupportRequestsRepository().Update(supportRequests);
                    SpClient spClient = GetClientRepository().GetByRecNo(supportRequests.SrCurecno);
                    Emailqueue emailqueue = new Emailqueue();
                    emailqueue.FromEmail = "tcc@talman.com.au";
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
                    if (spSupportRequest.createSrNactd == null)
                    {
                        spSupportRequest.SrNactd = Convert.ToDateTime("1753-1-1 12:00:00.000");
                    }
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
                   
                    spSupportRequest.SrUpsfrn = this._signedInUserPrivilege.recno;
                    spSupportRequest.SrBugfix = "N";
                    if (spSupportRequest.SrType == 2) {  spSupportRequest.SrBugfix = "Y";}
                    if (spSupportRequest.ModAwaitingStatusFlag == true)
                    {
                        spSupportRequest.SrStat = "AWT MO ACT";
                    }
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
                SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(spSupportRequest.SrCurecno));
                if (spClient != null)
                {
                    spSupportRequest.clientCuNo = spClient.CuName;
                    spSupportRequest.clientTelPhone = spClient.CuTelno;
                    SpContract spContract = this._ctx.SpContracts.FirstOrDefault(x => x.CoCurecno.Equals(spClient.CuRecno) && x.CoType == "SLA" && x.CoActflg == true);
                    if (spContract != null)
                    {
                        spSupportRequest.FromSlaDate = spContract.CoStdate;
                        spSupportRequest.ToSlaDate = spContract.CoEndate;
                        spSupportRequest.TotalSlaHr = spContract.CoSupphrs;

                        // Assuming spContract is a variable available in your context
                        string query1 = $@"SELECT * FROM spTimesheet WHERE ts_srrecno IN (SELECT sr_recno FROM spSupportRequests WHERE sr_curecno = {spClient.CuRecno}) AND ts_sttime >= '{spContract.CoStdate:yyyy-MM-dd HH:mm:ss}' AND ts_sttime <= '{spContract.CoEndate:yyyy-MM-dd HH:mm:ss}'";
                        List<SpTimesheet> timeSheetList = _ctx.SpTimesheets.FromSqlRaw(query1).AsNoTracking().ToList();

                        if (timeSheetList != null && timeSheetList.Count > 0)
                        {
                            foreach (var timesheet in timeSheetList)
                            {
                                spSupportRequest.SlaHrUsed = spSupportRequest.SlaHrUsed + timesheet.TsMinutes;
                            }
                        }
                        spSupportRequest.SlaHrUsed /= 60;
                    }
                    spSupportRequest.validSla = "Valid";
                    if (spSupportRequest.TotalSlaHr == 0)
                    {
                        spSupportRequest.validSla = "Invalid";
                    }
                    if (spSupportRequest.TotalSlaHr > 0 && spSupportRequest.TotalSlaHr < spSupportRequest.SlaHrUsed)
                    {
                        spSupportRequest.validSla = "Invalid";
                    }
                    if (DateTime.Now > spSupportRequest.ToSlaDate || DateTime.Now < spSupportRequest.FromSlaDate)
                    {
                        spSupportRequest.validSla = "Invalid";
                    }
                }

                SpClient spClientPhone = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(spSupportRequest.SrCurecno));
                if (spClientPhone != null)
                {
                    spSupportRequest.teliphone = spClientPhone.CuTelno;
                }
                SpClient spClientAvraite = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(spSupportRequest.SrCurecno));
                if (spClientAvraite != null)
                {
                    spSupportRequest.abbreviated = spClientAvraite.CuAbvdial;
                }
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spSupportRequest.SrLogsfrn));
                if (spStaff != null)
                {
                    spSupportRequest.loggedBy = spStaff.SfName;
                }
                SpStaff spStaffTo = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spSupportRequest.SrAsgsfrn));
                if (spStaffTo != null)
                {
                    spSupportRequest.assingTo = spStaffTo.SfName;
                }
                SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjRecno.Equals(spSupportRequest.SrPjrecno));
                if (spProject != null)
                {
                    spSupportRequest.project = spProject.PjNo;
                }
                if (!String.IsNullOrEmpty(spSupportRequest.SrQuotno))
                {
                    spSupportRequest.SrQuotno = null;
                }
                if (!String.IsNullOrEmpty(spSupportRequest.SrInvno))
                {
                    spSupportRequest.SrInvno = null;
                }
                SpContact contact = this._ctx.SpContacts.FirstOrDefault(x => x.CtName.Equals(spSupportRequest.SrContact));
                if (contact != null)
                {
                    spSupportRequest.ctRecno = contact.CtRecno;
                }
            }
            return spSupportRequest;
        }
        public SpSupportRequest GetRecno(int Recno)
        {
            SpSupportRequest spSupportRequest = GetSupportRequestsRepository().GetbySrRecno(Recno);
            if (spSupportRequest != null && spSupportRequest.SrCurecno > 0)
            {
                SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(spSupportRequest.SrCurecno));
                if (spClient != null)
                {
                    spSupportRequest.clientCuNo = spClient.CuName;
                    spSupportRequest.clientTelPhone = spClient.CuTelno;
                }

                SpClient spClientPhone = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(spSupportRequest.SrCurecno));
                if (spClientPhone != null)
                {
                    spSupportRequest.teliphone = spClientPhone.CuTelno;
                }
                SpClient spClientAvraite = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(spSupportRequest.SrCurecno));
                if (spClientAvraite != null)
                {
                    spSupportRequest.abbreviated = spClientAvraite.CuAbvdial;
                }
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spSupportRequest.SrLogsfrn));
                if (spStaff != null)
                {
                    spSupportRequest.loggedBy = spStaff.SfName;
                }
                SpStaff spStaffTo = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(spSupportRequest.SrAsgsfrn));
                if (spStaffTo != null)
                {
                    spSupportRequest.assingTo = spStaffTo.SfName;
                }
                SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjRecno.Equals(spSupportRequest.SrPjrecno));
                if (spProject != null)
                {
                    spSupportRequest.project = spProject.PjNo;
                }
                if (!String.IsNullOrEmpty(spSupportRequest.SrQuotno))
                {
                    spSupportRequest.SrQuotno = null;
                }
                if (!String.IsNullOrEmpty(spSupportRequest.SrInvno))
                {
                    spSupportRequest.SrInvno = null;
                }
                SpContact contact = this._ctx.SpContacts.FirstOrDefault(x => x.CtName.Equals(spSupportRequest.SrContact));
                if (contact != null)
                {
                    spSupportRequest.ctRecno = contact.CtRecno;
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

        public string GetDashboardDataForSROpenVsClosed(string clientRecNo)
        {
            List<string> labelList = new List<string>() { "Open", "Closed"};
            List<Double> seriesList = new List<Double>();

            seriesList.Add(10.00);
            seriesList.Add(5.00);

            JObject JObjectSROpenVsClosed = new JObject(
                             new JProperty("series", seriesList),
                             new JProperty("labels", labelList));
            return JObjectSROpenVsClosed.ToString();
        }
        public ErrorMessageException ChangeStatus(SpSupportRequest spSupportRequest)
        {
            var response = new ErrorMessageException();

            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var supportRequest = GetSupportRequestsRepository().GetbySrRecno(spSupportRequest.SrRecno);
                    if (supportRequest == null)
                    {
                        response.errorMsg = "Support request not found.";
                        return response;
                    }

                    var oldStatus = supportRequest.SrStat;
                    supportRequest.SrUpdate = DateTime.Now;
                    supportRequest.SrUpsfrn = this._signedInUserPrivilege.recno;

                    // Handle the case where status change requires additional checks
                    if (spSupportRequest.ChangeStatus.Equals("COMPLETED", StringComparison.OrdinalIgnoreCase) && spSupportRequest.ChangeStatus.Equals("MOD COMP", StringComparison.OrdinalIgnoreCase))
                    {
                        var spModSrLink = GetModSrLinkRepository().GetListBySrNo(supportRequest.SrNo);
                        if (spModSrLink != null && spModSrLink.Count > 0)
                        {
                            foreach (var link in spModSrLink)
                            {
                                var spModification = GetModificationRepository().GetByMoNo(link.MsMono);
                                if (spModification == null)
                                {
                                    response.errorMsg = "Modification not found for MoNo " + link.MsMono;
                                    return response;
                                }

                                if (spModification.MoStatus.Trim().Equals("COMPLETED", StringComparison.OrdinalIgnoreCase))
                                {
                                    // All modifications must be completed to proceed
                                    supportRequest.SrStat = spSupportRequest.ChangeStatus;
                                }
                                else
                                {
                                    response.errorMsg = "Status of modification " + spModification.MoNo + " is not completed.";
                                    return response;
                                }
                            }
                        }
                        else
                        {
                            response.errorMsg = "No linked modifications found.";
                            return response;
                        }
                    }
                    else
                    {
                        supportRequest.SrStat = spSupportRequest.ChangeStatus;
                    }

                    GetSupportRequestsRepository().Update(supportRequest);
                    this.addHistory(supportRequest.SrRecno, spSupportRequest.ChangeStatus, oldStatus);

                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    // Consider logging the exception details somewhere for further analysis
                    response.errorMsg = "An error occurred while updating the support request status: " + e.Message;
                    // Optionally, log the stack trace if needed
                    // Log.Error("Exception details: " + e.StackTrace);
                }

                return response;
            }
        }

        public SpSrstatusHistory addHistory(int srRecno, string ChangeStatus, string srStatus)
        {
            SpSrstatusHistory srstatusHistory = new SpSrstatusHistory()
            {
                SsRecno = 0,
                SsCrdate = DateTime.Now,
                SsCrlogin = this._signedInUserPrivilege.name,
                SsNewstat = ChangeStatus,
                SsOldstat = srStatus,
                SsSrrecno = srRecno,
                SsUpdate = DateTime.Now,
                SsUplogin = this._signedInUserPrivilege.name,

            };
            GetSpSrstatusHistoryRepository().Create(srstatusHistory);
            return srstatusHistory;
        }
        public SupportRequestsListEnvelope GetAllDropdownList()
        {
            return GetSupportRequestsRepository().GetAllDropdownList();
        }
    }
}
