
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/System/")]
    [ApiController]
    public class SystemController : RootApiController
    {                
        [HttpGet("list")]
        public SystemListEnvelope SystemList([FromQuery] SystemListHelper listHelper)
        {
            SystemListEnvelope envelope = this._btx.GetSpSystemTableManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{SyRecno}")]
        public SpSystemTable GetSystem(int SyRecno)
        {
            return this._btx.GetSpSystemTableManager().Get(SyRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpSystemTable SaveSystem([FromBody] SpSystemTable spSystem)
        {
            this._btx.GetSpSystemTableManager().Create(spSystem);
            return spSystem;
        }
        [HttpPost]
        [Route("Update/")]
        public SpSystemTable UpdateSystem([FromBody] SpSystemTable cargo)
        {
            this._btx.GetSpSystemTableManager().Update(cargo);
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

