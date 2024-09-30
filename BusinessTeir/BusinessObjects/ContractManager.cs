using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Diagnostics.Contracts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BusinessTeir.BusinessObjects
{
    public class ContractManager : RootManager
    {
        string[] MonthArray = { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
        public ContractManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public ContractListEnvelope GetListEnvelope(ContractListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ContractListHelper();
            }
            return GetContractRepository().GetListEnvelope(listHelper);
        }
        public void Create(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    spContract.CoStdate = GetContractStartDate(spContract.CoInvfreq.Trim(), spContract.CoInvmnth);
                    spContract.CoEndate = GetContractEndDate(spContract.CoInvfreq.Trim(), spContract.CoStdate);


                    spContract.CoCrdate = DateTime.Now;
                    spContract.CoSentd = Convert.ToDateTime("1899-12-30 00:00:00.000");
                    spContract.CoSentd = Convert.ToDateTime("1899-12-30 00:00:00.000");
                    spContract.CoUpdate = Convert.ToDateTime("1899-12-30 00:00:00.000");
                    spContract.CoActflg = true;
                    GetContractRepository().Create(spContract);
                    ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                    clientContractAuditLog.RecNo = 0;
                    clientContractAuditLog.RecordNo = spContract.CoRecno;
                    clientContractAuditLog.ActionDate = DateTime.Now;
                    clientContractAuditLog.Actions = "Create";
                    clientContractAuditLog.Entity = "Contract";
                    clientContractAuditLog.NewFee = spContract.CoUserfee;
                    clientContractAuditLog.NewInvoicePrequency = spContract.CoInvfreq;
                    clientContractAuditLog.NewAnniversaryMonth = spContract.CoInvmnth;
                    clientContractAuditLog.NewSupportIncluded = spContract.CoSupphrs;
                    clientContractAuditLog.NewLicencedDbs = spContract.CoDbs;
                    GetClientContractAuditLogRepository().Create(clientContractAuditLog);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Contract it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public DateTime GetContractStartDate(string freq, string month)
        {
            DateTime startDate = new DateTime();
            int datePart = 1;
            int monthPart = 1;
            int yearPart = DateTime.Now.Year;
            int index = Array.FindIndex(MonthArray, row => row == month);
            monthPart = index + 1;
            startDate = new DateTime(yearPart, monthPart, datePart);
            return startDate;
        }

        public DateTime GetContractEndDate(string freq, DateTime startDate)
        {
            DateTime endDate = new DateTime();
            if (freq == "MONTH")
            {
                int numberOfDays = DateTime.DaysInMonth(startDate.Year, startDate.Month);
                endDate = new DateTime(startDate.Year, startDate.Month, numberOfDays);
            }
            if (freq == "QUARTER")
            {
                DateTime newDate = startDate.AddMonths(3);
                int numberOfDays = DateTime.DaysInMonth(newDate.Year, newDate.Month);
                endDate = new DateTime(newDate.Year, newDate.Month, numberOfDays);
            }
            if (freq == "6 MONTH")
            {
                DateTime newDate = startDate.AddMonths(6);
                int numberOfDays = DateTime.DaysInMonth(newDate.Year, newDate.Month);
                endDate = new DateTime(newDate.Year, newDate.Month, numberOfDays);
            }
            if (freq == "YEAR")
            {
                DateTime newDate = startDate.AddYears(1);
                int numberOfDays = DateTime.DaysInMonth(newDate.Year, newDate.Month);
                endDate = new DateTime(newDate.Year, newDate.Month, numberOfDays);
            }
            return endDate;
        }

        public void Update(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpContract? contract = this._ctx.SpContracts.FirstOrDefault(x => x.CoRecno.Equals(spContract.CoRecno));
                    if (spContract.createcoCrdate != null)
                    {
                        spContract.CoCrdate = (DateTime)spContract.createcoCrdate;
                    }
                    if (spContract.createcoEndate != null)
                    {
                        spContract.CoEndate = (DateTime)spContract.createcoEndate;
                    }
                    if (spContract.createcoSentd != null)
                    {
                        spContract.CoSentd = (DateTime)spContract.createcoSentd;
                    }
                    if (spContract.createcoStdate != null)
                    {
                        spContract.CoSentd = (DateTime)spContract.createcoStdate;
                    }
                    if (spContract.createcoUpdate != null)
                    {
                        spContract.CoUpdate = (DateTime)spContract.createcoUpdate;
                    }
                    if (spContract.CoCrlogin == null) { spContract.CoCrlogin = "        "; }

                    if (spContract.CoUplogin == null) { spContract.CoUplogin = "        "; }

                    if (spContract.CoInvtext == null) { spContract.CoInvtext = "        "; }

                    if (spContract.CoRvwmnth == null) { spContract.CoRvwmnth = "        "; }

                    if (spContract.CoCurr == null) { spContract.CoCurr = "        "; }

                    GetContractRepository().Update(spContract);

                    ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                    clientContractAuditLog.RecNo = 0;
                    clientContractAuditLog.RecordNo = spContract.CoRecno;
                    clientContractAuditLog.ActionDate = DateTime.Now;
                    clientContractAuditLog.ActionBy = this._signedInUserPrivilege.recno;
                    clientContractAuditLog.Actions = "Update";
                    clientContractAuditLog.Entity = "Contract";
                    if (spContract.CoUserfee != contract.CoUserfee)
                    {
                        clientContractAuditLog.PrevFee = contract.CoUserfee;
                        clientContractAuditLog.NewFee = spContract.CoUserfee;
                    }
                    if (spContract.CoInvfreq != contract.CoInvfreq)
                    {
                        clientContractAuditLog.PrevInvoicePrequency = contract.CoInvfreq;
                        clientContractAuditLog.NewInvoicePrequency = spContract.CoInvfreq;
                    }
                    if (spContract.CoInvmnth != contract.CoInvmnth)
                    {
                        clientContractAuditLog.PrevAnniversaryMonth = contract.CoInvmnth;
                        clientContractAuditLog.NewAnniversaryMonth = spContract.CoInvmnth;
                    }
                    if (spContract.CoSupphrs != contract.CoSupphrs)
                    {
                        clientContractAuditLog.PrevSupportIncluded = contract.CoSupphrs;
                        clientContractAuditLog.NewSupportIncluded = spContract.CoSupphrs;
                    }
                    if (spContract.CoDbs != contract.CoDbs)
                    {
                        clientContractAuditLog.PrevLicencedDbs = contract.CoDbs;
                        clientContractAuditLog.NewLicencedDbs = spContract.CoDbs;
                    }
                    GetClientContractAuditLogRepository().Create(clientContractAuditLog);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Contract it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public List<SpContract> GetDetailByCoCuRecno(int coCurecno)
        {
            return GetContractRepository().GetDetailByCoCuRecno(coCurecno);
        }
        public void addNewDbCount(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var contract = GetContractRepository().Get(spContract.CoRecno);

                    ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                    clientContractAuditLog.RecNo = 0;
                    clientContractAuditLog.RecordNo = spContract.CoRecno;
                    clientContractAuditLog.ActionDate = DateTime.Now;
                    clientContractAuditLog.ActionBy = this._signedInUserPrivilege.recno;
                    clientContractAuditLog.Actions = "Update";
                    clientContractAuditLog.Entity = "Contract";
                    spContract.NewLicnDbCount = spContract.NewLicnDbCount == null ? 0 : spContract.NewLicnDbCount;
                    spContract.NewAdditionalDbFee = spContract.NewAdditionalDbFee == null ? 0 : spContract.NewAdditionalDbFee;
                    if (spContract.NewLicnDbCount != contract.CoDbs)
                    {
                        clientContractAuditLog.PrevLicencedDbs = contract.CoDbs;
                        clientContractAuditLog.NewLicencedDbs = spContract.NewLicnDbCount;
                    }
                    if (spContract.NewAdditionalDbFee != contract.CoDbfee)
                    {
                        clientContractAuditLog.PrevFee = contract.CoDbfee;
                        clientContractAuditLog.NewFee = spContract.NewAdditionalDbFee;
                    }
                    GetClientContractAuditLogRepository().Create(clientContractAuditLog);

                    contract.CoDbfee = (decimal)spContract.NewAdditionalDbFee;
                    contract.CoDbs = (int)spContract.NewLicnDbCount;
                    GetContractRepository().Update(contract);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Contract it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public void updateContractForm(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var contract = GetContractRepository().Get(spContract.CoRecno);
                    ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                    clientContractAuditLog.RecNo = 0;
                    clientContractAuditLog.RecordNo = spContract.CoRecno;
                    clientContractAuditLog.ActionDate = DateTime.Now;
                    clientContractAuditLog.ActionBy = this._signedInUserPrivilege.recno;
                    clientContractAuditLog.Actions = "Update";
                    clientContractAuditLog.Entity = "Contract";
                    if (spContract.CoUserfee != contract.CoUserfee)
                    {
                        clientContractAuditLog.PrevFee = contract.CoUserfee;
                        clientContractAuditLog.NewFee = spContract.CoUserfee;
                    }
                    if (spContract.CoInvfreq != contract.CoInvfreq)
                    {
                        clientContractAuditLog.PrevInvoicePrequency = contract.CoInvfreq;
                        clientContractAuditLog.NewInvoicePrequency = spContract.CoInvfreq;
                    }
                    if (spContract.CoInvmnth != contract.CoInvmnth)
                    {
                        clientContractAuditLog.PrevAnniversaryMonth = contract.CoInvmnth;
                        clientContractAuditLog.NewAnniversaryMonth = spContract.CoInvmnth;
                    }
                    if (spContract.CoSupphrs != contract.CoSupphrs)
                    {
                        clientContractAuditLog.PrevSupportIncluded = contract.CoSupphrs;
                        clientContractAuditLog.NewSupportIncluded = spContract.CoSupphrs;
                    }
                    if (spContract.CoDbs != contract.CoDbs)
                    {
                        clientContractAuditLog.PrevLicencedDbs = contract.CoDbs;
                        clientContractAuditLog.NewLicencedDbs = spContract.CoDbs;
                    }
                    GetClientContractAuditLogRepository().Create(clientContractAuditLog);
                    contract.CoInvfreq = spContract.CoInvfreq;
                    contract.CoInvmnth = spContract.CoInvmnth;
                    contract.CoUserfee = spContract.CoUserfee;
                    contract.CoSupphrs = spContract.CoSupphrs;
                    GetContractRepository().Update(contract);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Contract it's dependents in DB: " + e.StackTrace);
                }
            }
        }

        public void changeStatusInActive(int coRecno)
        {
            GetContractRepository().changeStatusInActive(coRecno);
        }
    }
}
