using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

namespace BusinessTeir.BusinessObjects
{
    public class ClientContractAuditLogManager : RootManager
    {
        public ClientContractAuditLogManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public ClientContractAuditLogListEnvelope GetListEnvelope(ClientContractAuditLogListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientContractAuditLogListHelper();
            }
            return GetClientContractAuditLogRepository().GetListEnvelope(listHelper);
        }
        public ClientContractAuditLogListEnvelope GetListEnvelopeByAction(ClientContractAuditLogListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientContractAuditLogListHelper();
            }
            return GetClientContractAuditLogRepository().GetListByActionEnvelope(listHelper);
        }
        public ClientContractAuditLogListEnvelope GetListByDateEnvelope(ClientContractAuditLogListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ClientContractAuditLogListHelper();
            }
            return GetClientContractAuditLogRepository().GetListByDateEnvelope(listHelper);
        }
        public ClientContractAuditLog Get(int RecNo)
        {
            return GetClientContractAuditLogRepository().Get(RecNo);
        }
        public void Create(ClientContractAuditLog clientContractAuditLog)
        {
            GetClientContractAuditLogRepository().Create(clientContractAuditLog);
        }
        public void DeleteClientContractAuditLog(int RecNo)
        {
            GetClientContractAuditLogRepository().DeleteClientContractAuditLog(RecNo);
        }
        public void Update(ClientContractAuditLog clientContractAuditLog)
        {
            GetClientContractAuditLogRepository().Update(clientContractAuditLog);
        }
    }
}
