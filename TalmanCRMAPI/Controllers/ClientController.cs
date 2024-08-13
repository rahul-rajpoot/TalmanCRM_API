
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

        [HttpPost("UpdateClientForCpi")]
        public void UpdateClientForCpi([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().UpdateClientForCpi(spClient);
        }

        [HttpPost("UpdateClientForTech")]
        public void UpdateClientForTech([FromBody] SpClient spClient)
        {
            this._btx.GetClientManager().UpdateClientForTech(spClient);
        }


        /* [Route("CreateClient/")]
         public SpClient SaveCargo([FromBody] SpClient spClient)
         {
             this._btx.GetClientManager().Create(spClient);
             return spClient;
         }*/
        /*[HttpPost]
        [Route("DeleteClient")]
        public void deleteCargo(Guid cuNo)
        {
            this._btx.GetClientManager().Delete(cuNo);
        }*/

        [HttpGet("GetDetailByCuRecno/{cuRecno}")]
        public List<SpClient> GetDetailByCtCuRecno(int cuRecno)
        {
            return this._btx.GetClientManager().GetDetailByCtCuRecno(cuRecno);
        }

        [HttpPost]
        [Route("delete/{cuRecno}")]
        public void delete(int cuRecno)
        {
            this._btx.GetClientManager().Delete(cuRecno);
        }
        [HttpGet("allList")]
        public  List<SpClient> ClientAllList()
        {
            List<SpClient> allList = this._btx.GetClientManager().getAllClient();
            return allList;
        }
        [HttpGet("fullList")]
        public ClientListEnvelope FullList([FromQuery] ClientListHelper listHelper)
        {
            ClientListEnvelope envelope = this._btx.GetClientManager().FullList(listHelper);
            return envelope;
        }
        [HttpGet("GetClientSyaytemListByCuNo/{CuRecno}")]
        public List<SpClientSystem> GetClientSyaytemListByCuNo(int CuRecno)
        {
            return this._btx.GetClientManager().GetClientSyaytemListByCuNo(CuRecno);
        }

    }
}

