
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/SupportRequests/")]
    [ApiController]
    public class SupportRequestsController : RootApiController
    {                
        [HttpGet("list")]
        public SupportRequestsListEnvelope SupportRequestsList([FromQuery] SupportRequestsListHelper listHelper)
        {
            SupportRequestsListEnvelope envelope = this._btx.GetSupportRequestsManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{srNo}")]
        public SpSupportRequest GetSupportRequest(string SrNo)
        {
            return this._btx.GetSupportRequestsManager().Get(SrNo);
        }
        [HttpGet("getSRByRecno/{Recno}")]
        public SpSupportRequest getSRByRecno(int Recno)
        {
            return this._btx.GetSupportRequestsManager().GetRecno(Recno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpSupportRequest SaveSupportRequest([FromBody] SpSupportRequest spSupportRequest)
        {
            this._btx.GetSupportRequestsManager().Create(spSupportRequest);
            return spSupportRequest;
        }
        [HttpPost]
        [Route("Update/")]
        public SpSupportRequest UpdateSupportRequest([FromBody] SpSupportRequest spSupportRequest)
        {
            this._btx.GetSupportRequestsManager().Update(spSupportRequest);
            return spSupportRequest;
        }
        [HttpPost]
        [Route("saveDescription/")]
        public SpSupportRequest SaveDescription([FromBody] SpSupportRequest spSupportRequest)
        {
            this._btx.GetSupportRequestsManager().saveDescription(spSupportRequest);
            return spSupportRequest;
        }

        [HttpGet("GetAllList")]
        public List<SpSupportRequest> GetAllList()
        {
            return this._btx.GetSupportRequestsManager().GetAllList();
        }
        [HttpGet("AllListByEnvelope")]
        public SupportRequestsListEnvelope AllList([FromQuery] SupportRequestsListHelper listHelper)
        {
            SupportRequestsListEnvelope envelope = this._btx.GetSupportRequestsManager().GetAllList(listHelper);
            return envelope;
        }
        [HttpPost]
        [Route("changeStatus")]
        public ErrorMessageException changeStatus([FromBody] SpSupportRequest spSupportRequest)
        {
            return this._btx.GetSupportRequestsManager().ChangeStatus(spSupportRequest); ;
        }
        [HttpGet("All/list")]
        public SupportRequestsListEnvelope ClientList()
        {
            SupportRequestsListEnvelope envelope = this._btx.GetSupportRequestsManager().GetAllDropdownList();
            return envelope;
        }
    }
}