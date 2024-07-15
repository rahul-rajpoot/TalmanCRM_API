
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
        public SpMajorRelease SaveMajorRelease([FromBody] SpMajorRelease MrRelno)
        {
            this._btx.GetMajorRelease().Create(MrRelno);
            return MrRelno;
        }
        [HttpPost]
        [Route("Update/")]
        public SpMajorRelease UpdateMajorRelease([FromBody] SpMajorRelease MrRecno)
        {
            this._btx.GetMajorRelease().Update(MrRecno);
            return MrRecno;
        }
        [HttpPost]
        [Route("delete/{MrRecno}")]
        public void delete(int MrRecno)
        {
            this._btx.GetMajorRelease().Delete(MrRecno);
        }

    }
}
