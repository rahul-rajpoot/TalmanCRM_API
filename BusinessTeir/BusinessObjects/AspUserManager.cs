using BusinessTeir.Framework.Utils;
using DAOTeir.ListHelpers;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System.Diagnostics.Contracts;


namespace BusinessTeir.BusinessObjects
{
    public class AspUserManager : RootManager
    {
        public AspUserManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        public AspUserListEnvelope GetListEnvelope(AspUserListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new AspUserListHelper();
            }
            return GetAspUserRepository().GetListEnvelope(listHelper);
        }
        public void Create(AspUser aspUser)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try

                {
                    var contract = GetContractRepository().Get(aspUser.ContractRecNo);
                    contract.CoUsers = contract.CoUsers + 1;
                    GetContractRepository().Update(contract);                   
                    GetAspUserRepository().Create(aspUser);
                    aspUser.AddedBy = this._signedInUserPrivilege.recno;
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(AspUser aspUser)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetAspUserRepository().Update(aspUser);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public AspUser Get(int Recno)
        {
            AspUser aspUser = GetAspUserRepository().Get(Recno);          
            return aspUser;
        }

        public void changeStatusInSetup(int recNo)
        {
            GetAspUserRepository().changeStatusInSetup(recNo);
        }
        public void changeStatusActive(int recNo)
        {
            GetAspUserRepository().changeStatusActive(recNo);
        }
        public void changeStatusDeleted(int recNo)
        {
            GetAspUserRepository().changeStatusDeleted(recNo, this._signedInUserPrivilege.recno);
        }
        public void CreateMultipleUser(SpContract contracts)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    var contractuserCount = 0;
                    foreach (AspUser user in contracts.licencUserList)
                    {
                        contractuserCount = contractuserCount + 1;
                        user.DateAdded=DateTime.Now;
                        user.Status = "In Setup";
                        user.AddedBy = this._signedInUserPrivilege.recno;
                        GetAspUserRepository().Create(user);
                    }
                    var contract = GetContractRepository().Get(contracts.CoRecno);
                    var prevCount = contract.CoUsers;
                    contract.CoUsers = contract.CoUsers + contractuserCount;
                    GetContractRepository().Update(contract);
                    ClientContractAuditLog clientContractAuditLog = new ClientContractAuditLog();
                    clientContractAuditLog.RecNo = 0;
                    clientContractAuditLog.RecordNo = contracts.CoRecno;
                    clientContractAuditLog.ActionDate = DateTime.Now;
                    clientContractAuditLog.Actions = "Update";
                    clientContractAuditLog.Entity = "Contract";
                    if (prevCount != contract.CoUsers)
                    {
                        clientContractAuditLog.PrevLicencedUsers = prevCount;
                        clientContractAuditLog.NewLicencedUsers = contract.CoUsers;
                    }
                    GetClientContractAuditLogRepository().Create(clientContractAuditLog);
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating Client  it's dependents in DB: " + e.StackTrace);
                }
            }
        }
    }
}
