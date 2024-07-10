 using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/SoftwareMaster/")]
    [ApiController]
    public class SoftwareMasterController : RootApiController
    {
        [HttpGet("list")]
        public SoftwareMasterListEnvelope SoftwareMasterList([FromQuery] SoftwareMasterListHelper listHelper)
        {
            SoftwareMasterListEnvelope envelope = this._btx.GetSoftwareMasterManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{SmRecno}")]
        public SpSoftwareMaster GetSoftwareMaster(int SmRecno)
        {
            return this._btx.GetSoftwareMasterManager().Get(SmRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpSoftwareMaster SaveSoftwareMaster([FromBody] SpSoftwareMaster spSoftwareMaster)
        {
            this._btx.GetSoftwareMasterManager().Create(spSoftwareMaster);
            return spSoftwareMaster;
        }
        [HttpPost]
        [Route("Update/")]
        public SpSoftwareMaster UpdateSoftwareMaster([FromBody] SpSoftwareMaster cargo)
        {
            this._btx.GetSoftwareMasterManager().Update(cargo);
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

