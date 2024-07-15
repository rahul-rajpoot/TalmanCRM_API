
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/MajorRelease/")]
    [ApiController]
    public class SpModificationController : RootApiController
    {
        [HttpGet("list")]
        public SpModificationListEnvelope SpModificationsList([FromQuery] SpModificationListHelper listHelper)
        {
            SpModificationListEnvelope envelope = this._btx.GetSpModificationManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{MoRecno}")]
        public SpModification GeSpModification(int MoRecno)
        {
            return this._btx.GetSpModificationManager().Get(MoRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpModification SaveSpModification([FromBody] SpModification MoNo)
        {
            this._btx.GetSpModificationManager().Create(MoNo);
            return MoNo;
        }
        [HttpPost]
        [Route("Update/")]
        public SpModification UpdateSpModification([FromBody] SpModification MoRecno)
        {
            this._btx.GetSpModificationManager().Update(MoRecno);
            return MoRecno;
        }
        [HttpPost]
        [Route("delete/{MoRecno}")]
        public void delete(int MoRecno)
        {
            this._btx.GetSpModificationManager().Delete(MoRecno);
        }

    }
}
