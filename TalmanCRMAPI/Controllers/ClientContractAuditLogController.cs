
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/ClientContractAuditLog/")]
    [ApiController]
    public class ClientContractAuditLogController : RootApiController
    {
        [HttpGet("list")]
        public ClientContractAuditLogListEnvelope ClientContractAuditLogList([FromQuery] ClientContractAuditLogListHelper listHelper) 
        {
            ClientContractAuditLogListEnvelope envelope = this._btx.GetClientContractAuditLogManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("listbyAction")]
        public ClientContractAuditLogListEnvelope ClientContractAuditLogListByAction([FromQuery] ClientContractAuditLogListHelper listHelper)
        {
            ClientContractAuditLogListEnvelope envelope = this._btx.GetClientContractAuditLogManager().GetListEnvelopeByAction(listHelper);
            return envelope;
        }
        [HttpGet("listbyDate")]
        public ClientContractAuditLogListEnvelope listbyDate([FromQuery] ClientContractAuditLogListHelper listHelper)
        {
            ClientContractAuditLogListEnvelope envelope = this._btx.GetClientContractAuditLogManager().GetListByDateEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{RecNo}")]
        public ClientContractAuditLog GetClientContractAuditLogByRecno(int RecNo)
        {
            return this._btx.GetClientContractAuditLogManager().Get(RecNo);
        }

        [HttpPost("Create")]
        public void CreateClientContractAuditLog([FromBody] ClientContractAuditLog clientContractAuditLog)
        {
            this._btx.GetClientContractAuditLogManager().Create(clientContractAuditLog);
        }
        [HttpPost("Update/")]
        public ClientContractAuditLog UpdateItem([FromBody] ClientContractAuditLog clientContractAuditLog)
        {
            this._btx.GetClientContractAuditLogManager().Update(clientContractAuditLog);
            return clientContractAuditLog;
        }
        [HttpPost("DeleteItem/{id}")]
        public void DeleteClientContractAuditLog(int id)
        {
            this._btx.GetClientContractAuditLogManager().DeleteClientContractAuditLog(id);
        }

    }
}

