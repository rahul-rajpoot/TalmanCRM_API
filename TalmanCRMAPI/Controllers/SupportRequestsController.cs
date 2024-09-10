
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
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/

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
        [Route("changeStatusOutstand/{srRecno}")]
        public void changeStatusOutstand(string srRecno)
        {
            this._btx.GetSupportRequestsManager().changeStatusOutstand(srRecno);
        }


        [HttpPost]
        [Route("changeStatusApprove/{srRecno}")]
        public void changeStatusApprove(string srRecno)
        {
            this._btx.GetSupportRequestsManager().changeStatusApprove(srRecno);
        }


        [HttpPost]
        [Route("changeStatusComplete/{srRecno}")]
        public void changeStatusComplete(string srRecno)
        {
            this._btx.GetSupportRequestsManager().changeStatusComplete(srRecno);
        }

        [HttpPost]
        [Route("changeStatusModLogged/{srRecno}")]
        public void changeStatusModLogged(string srRecno)
        {
            this._btx.GetSupportRequestsManager().changeStatusModLogged(srRecno);
        }

        [HttpPost]
        [Route("changeStatusModApproved/{srRecno}")]
        public void changeStatusModApproved(string srRecno)
        {
            this._btx.GetSupportRequestsManager().changeStatusModApproved(srRecno);
        }

        [HttpPost]
        [Route("changeStatusModCompleted/{srRecno}")]
        public void changeStatusModCompleted(string srRecno)
        {
            this._btx.GetSupportRequestsManager().changeStatusModCompleted(srRecno);
        }

        [HttpPost]
        [Route("changeStatusInfo/{srRecno}")]
        public void changeStatusInfo(string srRecno)
        {
            this._btx.GetSupportRequestsManager().changeStatusInfo(srRecno);
        }

    }
   
}