
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("V22/Api/SupportRequests/")]
    [ApiController]
    public class SupportRequestsController : RootApiController
    {                
        [HttpGet("list")]
        public SupportRequestsListEnvelope LocationsList([FromQuery] SupportRequestsListHelper listHelper)
        {
            SupportRequestsListEnvelope envelope = this._btx.GetSupportRequestsManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{srNo}")]
        public SpSupportRequest GetPortVisit(string SrNo)
        {
            return this._btx.GetSupportRequestsManager().Get(SrNo);
        }
        [HttpPost]
        [Route("Create/")]
        public SpSupportRequest saveCargo([FromBody] SpSupportRequest spSupportRequest)
        {
            this._btx.GetSupportRequestsManager().Create(spSupportRequest);
            return spSupportRequest;
        }
        [HttpPost]
        [Route("editCargo/")]
        public SpSupportRequest editCargo([FromBody] SpSupportRequest cargo)
        {
            this._btx.GetSupportRequestsManager().Update(cargo);
            return cargo;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
    }
}

