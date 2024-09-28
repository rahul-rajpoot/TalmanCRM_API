using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Diagnostics.Contracts;

namespace BusinessTeir.BusinessObjects
{
    public class CpiIncrementManager : RootManager
    {
        public CpiIncrementManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public CpiIncrementListEnvelope GetListEnvelope(CpiIncrementListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new CpiIncrementListHelper();
            }
            return GetCpiIncreementRepository().GetListEnvelope(listHelper);
        }
        public CpiIncrementListEnvelope GetAllList(CpiIncrementListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new CpiIncrementListHelper();
            }
            return GetCpiIncreementRepository().GetAllList(listHelper);
        }
        public ErrorMessageException Create(CpiIncrement cpiIncreement)
        {
            ErrorMessageException response = new ErrorMessageException();
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    if (cpiIncreement.ClientRecNo==0 || cpiIncreement.ClientRecNo == null)
                    {
                        var cpiincrement = GetCpiIncreementRepository().GetByYear(cpiIncreement.Years);
                        if (cpiincrement == null)
                        {
                            GetCpiIncreementRepository().Create(cpiIncreement);
                            ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                            clientContractAuditLog.RecNo = 0;
                            clientContractAuditLog.CpiIncrementRecNo = cpiIncreement.RecNo;
                            clientContractAuditLog.ActionDate = DateTime.Now;
                            clientContractAuditLog.Actions = "Create";
                            clientContractAuditLog.Entity = "CPI Increment";
                            clientContractAuditLog.ActionBy = this._signedInUserPrivilege.recno;

                            clientContractAuditLog.NewCpiIncrement = cpiIncreement.CpiIncrement1;
                            GetClientContractAuditLogRepository().Create(clientContractAuditLog);
                            transaction.Commit();
                        }
                        else
                        {
                            response.errorMsg = "Record all ready exist for this year - " + cpiIncreement.Years;
                        }                               
                    }
                    if (cpiIncreement.ClientRecNo != 0 && cpiIncreement.ClientRecNo != null)
                    {
                        var cpiincrements = GetCpiIncreementRepository().GetByYearAndClientRecno(cpiIncreement.Years, cpiIncreement.ClientRecNo);
                        if (cpiincrements == null)
                        {
                            GetCpiIncreementRepository().Create(cpiIncreement);
                            ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                            clientContractAuditLog.RecNo = 0;
                            clientContractAuditLog.CpiIncrementRecNo = cpiIncreement.RecNo;
                            clientContractAuditLog.ActionDate = DateTime.Now;
                            clientContractAuditLog.Actions = "Create";
                            clientContractAuditLog.Entity = "CPI Increment";
                            clientContractAuditLog.ActionBy = this._signedInUserPrivilege.recno;
                            clientContractAuditLog.NewCpiIncrement = cpiIncreement.CpiIncrement1;
                            GetClientContractAuditLogRepository().Create(clientContractAuditLog);
                            transaction.Commit();
                        }
                        else
                        {
                            SpClient client = GetClientRepository().GetRecNo(cpiIncreement.ClientRecNo);
                            response.errorMsg = "Record all ready exist for this year -" + cpiIncreement.Years + " and customer -" + client.clientNameWithNo;
                        }
                    }

                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    //throw new Exception("Problem while creating CpiIncrement it's dependents in DB: " + e.StackTrace);
                    response.errorMsg=e.Message;
                }
            }
            return response;
        }
        public void Update(CpiIncrement cpiIncrement)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    CpiIncrement cpiIncrements = this.GetCpiIncreementRepository().Get(cpiIncrement.RecNo);
                    ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                    clientContractAuditLog.RecNo = 0;
                    clientContractAuditLog.CpiIncrementRecNo = cpiIncrement.RecNo;
                    clientContractAuditLog.ActionDate = DateTime.Now;
                    clientContractAuditLog.Actions = "Update";
                    clientContractAuditLog.Entity = "CPI Increment";
                    clientContractAuditLog.PreCpiIncrement = cpiIncrements.CpiIncrement1;
                    clientContractAuditLog.NewCpiIncrement = cpiIncrement.CpiIncrement1;
                    clientContractAuditLog.ActionBy = this._signedInUserPrivilege.recno;
                    GetClientContractAuditLogRepository().Create(clientContractAuditLog);
                    GetCpiIncreementRepository().Update(cpiIncrement);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update CpiIncrement it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Delete(int RecNo)
        {
            GetCpiIncreementRepository().Delete(RecNo);
        }
        public CpiIncrement Get(int Recno)
        {
            CpiIncrement cpiIncreement = GetCpiIncreementRepository().Get(Recno);
            return cpiIncreement;
        }      
    }
}
