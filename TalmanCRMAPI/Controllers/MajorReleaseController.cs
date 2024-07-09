
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/MajorRelease/")]
    [ApiController]
    public class MajorReleaseController : RootApiController
    {
        [HttpGet("list")]
        public MajorReleaseListEnvelope MajorReleasesList([FromQuery] MajorReleaseListHelper listHelper)
        {
            MajorReleaseListEnvelope envelope = this._btx.GetMajorRelease().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{MrRecno}")]
        public SpMajorRelease GetMajorRelease(int MrRecno)
        {
            return this._btx.GetMajorRelease().Get(MrRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpMajorRelease SaveMajorRelease([FromBody] SpMajorRelease spMajorRelease)
        {
            this._btx.GetMajorRelease().Create(spMajorRelease);
            return spMajorRelease;
        }
        [HttpPost]
        [Route("Update/")]
        public SpMajorRelease UpdateMajorRelease([FromBody] SpMajorRelease spMajorRelease)
        {
            this._btx.GetMajorRelease().Update(spMajorRelease);
            return spMajorRelease;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
    }
}
