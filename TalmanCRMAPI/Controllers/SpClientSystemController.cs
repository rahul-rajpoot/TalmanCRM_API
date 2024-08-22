
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/ClientSystem/")]
    [ApiController]
    public class SpClientSystemController : RootApiController
    {                
        [HttpGet("list")]
        public SpClientSystemListEnvelope ClientSystemList([FromQuery] SpClientSystemListHelper listHelper)
        {
            SpClientSystemListEnvelope envelope = this._btx.GetSpClientSystemManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{CsRecno}")]
        public SpClientSystem GetSpClientSystem(int CsRecno)
        {
            return this._btx.GetSpClientSystemManager().Get(CsRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpClientSystem Save([FromBody] SpClientSystem spClientSystem)
        {
            this._btx.GetSpClientSystemManager().Create(spClientSystem);
            return spClientSystem;
        }
        [HttpPost]
        [Route("Update/")]
        public SpClientSystem Update([FromBody] SpClientSystem spClientSystem)
        {
            this._btx.GetSpClientSystemManager().Update(spClientSystem);
            return spClientSystem;
        }
        [HttpPost]
        [Route("delete/{id}")]
        public void delete(int id)
        {
            this._btx.GetSpClientSystemManager().Delete(id);
        }
        [HttpGet("GetClientSystemListbySrNo/{srNo}")]
        public List<SpClientSystem> GetClientSystemListbySrNo(int srNo)
        {
            return this._btx.GetSpClientSystemManager().GetListBySrNo(srNo);
        }
        [HttpPost]
        [Route("CreateClientSystem/{CuRecno}/{utCode}")]
        public void CreateClientSystem(int CuRecno, string utCode)
        {
            this._btx.GetSpClientSystemManager().CreateClientSystem(CuRecno, utCode);
        }
    }
}

