
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("V22/Api/System/")]
    [ApiController]
    public class SystemController : RootApiController
    {                
        [HttpGet("list")]
        public SystemListEnvelope LocationsList([FromQuery] SystemListHelper listHelper)
        {
            SystemListEnvelope envelope = this._btx.GetSpSystemTableManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{UtRecno}")]
        public SpSystemTable GetPortVisit(int UtRecno)
        {
            return this._btx.GetSpSystemTableManager().Get(UtRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpSystemTable saveCargo([FromBody] SpSystemTable spUser)
        {
            this._btx.GetSpSystemTableManager().Create(spUser);
            return spUser;
        }
        [HttpPost]
        [Route("editCargo/")]
        public SpSystemTable editCargo([FromBody] SpSystemTable cargo)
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

