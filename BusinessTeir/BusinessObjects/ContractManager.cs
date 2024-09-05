using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Diagnostics.Contracts;

namespace BusinessTeir.BusinessObjects
{
    public class ContractManager : RootManager
    {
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
                    spContract.CoCrdate = Convert.ToDateTime("1899-12-30 00:00:00.000");
                    spContract.CoEndate = Convert.ToDateTime("1899-12-30 00:00:00.000");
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
        public void Update(SpContract spContract)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    SpContract? contract = this._ctx.SpContracts.FirstOrDefault(x=>x.CoRecno.Equals(spContract.CoRecno));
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
                    contract.NewAdditionalDbFee=spContract.NewAdditionalDbFee;
                    contract.NewLicnDbCount=spContract.NewLicnDbCount;
                    GetContractRepository().Update(contract);

                    ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                    clientContractAuditLog.RecNo = 0;
                    clientContractAuditLog.RecordNo = spContract.CoRecno;
                    clientContractAuditLog.ActionDate = DateTime.Now;
                    clientContractAuditLog.ActionBy = this._signedInUserPrivilege.recno;
                    clientContractAuditLog.Actions = "Update";
                    clientContractAuditLog.Entity = "Contract";
                    if (spContract.CoDbs != contract.CoDbs)
                    {
                        clientContractAuditLog.PrevLicencedDbs = contract.CoDbs;
                        clientContractAuditLog.NewLicencedDbs = spContract.CoDbs;
                    }
                    if (spContract.CoUserfee != contract.CoUserfee)
                    {
                        clientContractAuditLog.PrevFee = contract.CoUserfee;
                        clientContractAuditLog.NewFee = spContract.CoUserfee;
                    }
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
