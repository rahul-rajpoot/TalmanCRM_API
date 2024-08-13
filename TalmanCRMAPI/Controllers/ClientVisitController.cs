
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/ClientVisit/")]
    [ApiController]
    public class ClientVisitController : RootApiController
    {
        [HttpGet("list")]
        public ClientVisitListEnvelope ClientVisitsList([FromQuery] ClientVisitListHelper listHelper)
        {
            ClientVisitListEnvelope envelope = this._btx.GetClientVisitManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{MrRecno}")]
        public SpClientVisit GetClientVisit(int MrRecno)
        {
            return this._btx.GetClientVisitManager().Get(MrRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpClientVisit SaveClientVisit([FromBody] SpClientVisit spClientVisit)
        {
            this._btx.GetClientVisitManager().Create(spClientVisit);
            return spClientVisit;
        }
        [HttpPost]
        [Route("Update/")]
        public SpClientVisit UpdateClientVisit([FromBody] SpClientVisit spClientVisit)
        {
            this._btx.GetClientVisitManager().Update(spClientVisit);
            return spClientVisit;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/

        [HttpGet("Staff/list")]
        public StaffListEnvelope StaffList()
        {
            StaffListEnvelope envelope = this._btx.GetSpStaffManager().GetDropdownList();
            return envelope;
        }
    }
}
