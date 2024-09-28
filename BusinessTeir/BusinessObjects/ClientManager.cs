using Business.Facade;
using BusinessTeir.ExportImport.Export.Client;
using BusinessTeir.Framework.Utils;
using DAOTeir.ListHelpers;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using static iTextSharp.text.pdf.AcroFields;

namespace BusinessTeir.BusinessObjects
{
    public class ClientManager : RootManager
    {
        protected BusinessContext _btx;
        public ClientManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);
        }
        public ClientListEnvelope GetListEnvelope(ClientListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientListHelper();
            }
            return GetClientRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpClient spClient)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spClient.CuUpdate = DateTime.Now;
                    spClient.CuCrdate = DateTime.Now;
                    spClient.CuBckupdt = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClient.CuFmsdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClient.CuRptdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClient.CuLupdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClient.CuSftdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClient.CuCnfrmdt = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClient.CuChgdate = Convert.ToDateTime("1900-01-01 00:00:00.000");
                    spClient.CuNo = "-";
                    var client = GetClientRepository().Create(spClient);
                    spClient.CuNo = client.CuRecno.ToString();
                    GetClientRepository().Update(client);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(SpClient spClient)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    /* spClient.CuUpdate = DateTime.Now;*/
                    /*spClient.CuCrdate = DateTime.Now;*/
                    if (spClient.createcuUpdate != null)
                    {
                        spClient.CuUpdate = (DateTime)spClient.createcuUpdate;
                    }
                    if (spClient.createcuUpdate != null)
                    {
                        spClient.CuCrdate = (DateTime)spClient.createcuUpdate;
                    }
                    if (spClient.createcuBckupdt != null)
                    {
                        spClient.CuBckupdt = (DateTime)spClient.createcuBckupdt;
                    }
                    if (spClient.createcuFmsdate != null)
                    {
                        spClient.CuFmsdate = (DateTime)spClient.createcuFmsdate;
                    }
                    if (spClient.createcuRptdate != null)
                    {
                        spClient.CuRptdate = (DateTime)spClient.createcuRptdate;
                    }
                    if (spClient.createcuLupdate != null)
                    {
                        spClient.CuLupdate = (DateTime)spClient.createcuLupdate;
                    }
                    if (spClient.createcuSftdate != null)
                    {
                        spClient.CuSftdate = (DateTime)spClient.createcuSftdate;
                    }
                    if (spClient.createcuCnfrmdt != null)
                    {
                        spClient.CuCnfrmdt = (DateTime)spClient.createcuCnfrmdt;
                    }

                    if (spClient.createcuChgdate != null)
                    {
                        spClient.CuChgdate = (DateTime)spClient.createcuChgdate;
                    }
                    if (spClient.CuBckupro == null) { spClient.CuBckupro = "        "; }

                    if (spClient.CuCrlogin == null) { spClient.CuCrlogin = "        "; }

                    if (spClient.CuCrm == null) { spClient.CuCrm = "        "; }

                    if (spClient.CuCtrxip == null) { spClient.CuCtrxip = "        "; }

                    if (spClient.CuCtrxpw == null) { spClient.CuCtrxpw = "        "; }
                    if (spClient.CuCtrxusr == null) { spClient.CuCtrxusr = "        "; }
                    if (spClient.CuDisk == null) { spClient.CuDisk = "        "; }
                    if (spClient.CuIntcomm == null) { spClient.CuIntcomm = "        "; }
                    if (spClient.CuIntpwd == null) { spClient.CuIntpwd = "        "; }
                    if (spClient.CuIntsec == null) { spClient.CuIntsec = "        "; }
                    if (spClient.CuLgofl == null) { spClient.CuLgofl = "        "; }
                    if (spClient.CuLogin == null) { spClient.CuLogin = "        "; }
                    if (spClient.CuModemno == null) { spClient.CuModemno = "        "; }
                    if (spClient.CuModemty == null){ spClient.CuModemty = "        ";}
                    if (spClient.CuNetwork == null) { spClient.CuNetwork = "        "; }
                    if (spClient.CuOpsys == null) { spClient.CuOpsys = "        "; }
                    if (spClient.CuOsverno == null) { spClient.CuOsverno = "        "; }
                    if (spClient.CuPayterm == null) { spClient.CuPayterm = "        "; }
                    if (spClient.CuPgxm == null) { spClient.CuPgxm = "        "; }
                    if (spClient.CuPsctry == null) { spClient.CuPsctry = "        "; }
                    if (spClient.CuPspcode == null) { spClient.CuPspcode = "        "; }
                    if (spClient.CuPsstate == null) { spClient.CuPsstate = "        "; }
                    if (spClient.CuPstown == null) { spClient.CuPstown = "        "; }
                    if (spClient.CuPxverno == null) { spClient.CuPxverno = "        "; }
                    if (spClient.CuRdpip == null) { spClient.CuRdpip = "        "; }
                    if (spClient.CuRdppwrd == null) { spClient.CuRdppwrd = "        "; }
                    if (spClient.CuRdpuser == null) { spClient.CuRdpuser = "        "; }
                    if (spClient.CuRelmthd == null) { spClient.CuRelmthd = "        "; }
                    if (spClient.CuSupsw == null) { spClient.CuSupsw = "        "; }
                    if (spClient.CuTape == null) { spClient.CuTape = "        "; }
                    if (spClient.CuDistrib == null) { spClient.CuDistrib = "        "; }
                    if (spClient.CuPsadd1 == null) { spClient.CuPsadd1 = "        "; }
                    if (spClient.CuPsadd2 == null) { spClient.CuPsadd2 = "        "; }
                    if (spClient.CuSwemail == null) { spClient.CuSwemail = "        "; }
                    if (spClient.CuVpnip == null) { spClient.CuVpnip = "        "; }
                    if (spClient.CuVpnuser == null) { spClient.CuVpnuser = "        "; }
                    if (spClient.CuVpnpwrd == null) { spClient.CuVpnpwrd = "        "; }
                    if (spClient.CuUplogin == null) { spClient.CuUplogin = "        "; }
                    if (spClient.CuCrlogin == null) { spClient.CuCrlogin = "        "; }
                    if (spClient.CuUser1 == null) { spClient.CuUser1 = "        "; }
                    if (spClient.CuUser2 == null) { spClient.CuUser2 = "        "; }
                    if (spClient.CuTowncde == null) { spClient.CuTowncde = "        "; }
                    if (spClient.CuType == null) { spClient.CuType = "        "; }
                    if (spClient.CuIndstry == null) { spClient.CuIndstry = "        "; }
                    GetClientRepository().Update(spClient);
                    transaction.Commit();

                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public void UpdateClientForCpi(SpClient spClient)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpClient spUpdateClient = GetClientRepository().Get(spClient.CuNo);
                    spUpdateClient.CpiIncrement = spClient.CpiIncrement;
                    GetClientRepository().Update(spUpdateClient);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public void UpdateClientForTech(SpClient spClient)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpClient spUpdateClient = GetClientRepository().Get(spClient.CuNo);
                    spUpdateClient.CuVpnip = spClient.CuVpnip;
                    spUpdateClient.CuVpnuser = spClient.CuVpnuser;
                    spUpdateClient.CuVpnpwrd = spClient.CuVpnpwrd;
                    spUpdateClient.CuCtrxip = spClient.CuCtrxip;
                    spUpdateClient.CuCtrxpw = spClient.CuCtrxpw;
                    spUpdateClient.CuCtrxusr = spClient.CuCtrxusr;
                    spUpdateClient.CuRdpip = spClient.CuRdpip;
                    spUpdateClient.CuRdppwrd = spClient.CuRdppwrd;
                    spUpdateClient.CuRdpuser = spClient.CuRdpuser;
                    spUpdateClient.CuPayterm = spClient.CuPayterm;
                    spUpdateClient.CuRelnote = spClient.CuRelnote;
                    GetClientRepository().Update(spUpdateClient);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public void Delete(int cuRecno)
        {
            GetClientRepository().Delete(cuRecno);
        }
        public SpClient Get(string cuNo)
        {
            SpClient spClient = GetClientRepository().Get(cuNo);
            if (!String.IsNullOrEmpty(spClient.CuType))
            {
                spClient.CuType = spClient.CuType.Trim();
            }
            if (String.IsNullOrEmpty(spClient.CuType))
            {
                spClient.CuType = null;
            }
            if (!String.IsNullOrEmpty(spClient.CuIndstry))
            {
                spClient.CuIndstry = spClient.CuIndstry.Trim();
            }
            if (String.IsNullOrEmpty(spClient.CuIndstry))
            {
                spClient.CuIndstry = null;
            }
            SpContract spContract = this._ctx.SpContracts.FirstOrDefault(x => x.CoCurecno.Equals(spClient.CuRecno) && x.CoType == "SLA" && x.CoActflg == true);
            if (spContract != null)
            {
                spClient.SlaFromDate = spContract.CoStdate;
                spClient.SlaToDate = spContract.CoEndate;
                spClient.TotalSlaHr = spContract.CoSupphrs;

                // Assuming spContract is a variable available in your context
                string query1 = $@"SELECT * FROM spTimesheet WHERE ts_srrecno IN (SELECT sr_recno FROM spSupportRequests WHERE sr_curecno = {spClient.CuRecno}) AND ts_sttime >= '{spContract.CoStdate:yyyy-MM-dd HH:mm:ss}' AND ts_sttime <= '{spContract.CoEndate:yyyy-MM-dd HH:mm:ss}'";
                List<SpTimesheet> timeSheetList = _ctx.SpTimesheets.FromSqlRaw(query1).AsNoTracking().ToList();

                if (timeSheetList != null && timeSheetList.Count > 0) 
                {
                    foreach (var timesheet in timeSheetList)
                    {
                        spClient.SlaHrUsed += timesheet.TsMinutes;
                    }
                }
                spClient.SlaHrUsed /= 60;

            }
            spClient.validSla = "Valid";
            if (spClient.TotalSlaHr == 0)
            {
                spClient.validSla = "Invalid";
            }
            if (spClient.TotalSlaHr > 0 && spClient.TotalSlaHr < spClient.SlaHrUsed)
            {
                spClient.validSla = "Invalid";
            }
            if (DateTime.Now > spClient.SlaToDate || DateTime.Now < spClient.SlaFromDate)
            {
                spClient.validSla = "Invalid";
            }
            return spClient;
        }
        public SpClient GetRecNo(int cuRecNo)
        {
            SpClient spClient = GetClientRepository().GetRecNo(cuRecNo);

            return spClient;
        }
        public ClientListEnvelope GetDropdownList()
        {
            return GetClientRepository().GetDropdownList();
        }
        public List<SpClient> GetDetailByCtCuRecno(int cuRecno)
        {
            return GetClientRepository().GetDetailByCtCuRecno(cuRecno);
        }
        public List<SpClient> GetClientListByLoginRecNo(int loginRecNo)
        {
            return GetClientRepository().GetClientListByLoginRecNo(loginRecNo);
        }
        public ClientReleaseListEnvelope ClientListByReleaseNo(ClientReleaseListHelper listHelper)
        {
            return GetClientRepository().ClientListByReleaseNo(listHelper);
        }
        public ClientListEnvelope GetListEnvelopeClient(ClientListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientListHelper();
            }
            return GetClientRepository().GetListEnvelopeClient(listHelper);
        }
        public List<SpClient> getAllClient()
        {
            return GetClientRepository().getAllClient();
        }
        public ClientListEnvelope FullList(ClientListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientListHelper();
            }
            return GetClientRepository().FullList(listHelper);
        }
        public List<SpClientSystem> GetClientSyaytemListByCuNo(int CuRecno)
        {
            return GetClientRepository().GetSystemList(CuRecno);
        }
        public ErrorMessageException SlaTimeSummaryReport(SpTimesheetListHelper listHelper)
        {
            ErrorMessageException response = new ErrorMessageException();

            List<SpTimesheet> timeSheet = GetSpTimesheetRepository().GetTimeSheetListClientPdf(listHelper);
            if (timeSheet != null && timeSheet.Count > 0)
            {
                response.body = new CustomerSlaTimes(this._btx, this._ctx, this._signedInUserPrivilege).PrintCustomerSlaTimesSummary(timeSheet, listHelper.StartDate, listHelper.EndDate, listHelper.CuRecno);

                response.success = true;
            }
            if (timeSheet.Count == 0)
            {
                response.errorMsg = "No Record Found.";
                response.success = false;
            }
            return response;
        }

        public void OnClientStatusChange(int cuRecno, bool status)
        {
            SpClient spClient = GetClientRepository().GetRecNo(cuRecno);
            if (spClient != null) { 
                spClient.CuObsolF = status;
                GetClientRepository().Update(spClient);
            }
        }
    }
}
