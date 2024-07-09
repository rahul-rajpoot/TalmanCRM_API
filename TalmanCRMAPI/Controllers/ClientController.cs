
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Client/")]
    [ApiController]
    public class ClientController : RootApiController
    {
        [HttpGet("list")]
        public ClientListEnvelope LocationsList([FromQuery] ClientListHelper listHelper)
        {
            ClientListEnvelope envelope = this._btx.GetClientManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{CuNo}")]
        public SpClient GetClint(string cuNo)
        {
            return this._btx.GetClientManager().Get(cuNo);
        }
        [HttpPost]
        [Route("Create/")]
        public SpClient saveCargo([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().Create(spClient);
            return spClient;
        }
        [HttpPost]
        [Route("editCargo/")]
        public SpClient editCargo([FromBody] SpClient cargo)
        {
            this._btx.GetClientManager().Update(cargo);
            return cargo;
        }
        [HttpPost("UpdateClient")]
        public void CreateOrUpdateCustomer([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().Update(spClient);
        }
        [Route("Create/")]
        public SpClient SaveCargo([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().Create(spClient);
            return spClient;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/


    }
}

