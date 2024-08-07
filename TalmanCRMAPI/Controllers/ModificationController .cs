
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/modifications/")]
    [ApiController]
    public class ModificationController : RootApiController
    {
        [HttpGet("list")]
        public ModificationListEnvelope SpModificationsList([FromQuery] ModificationListHelper listHelper)
        {
            ModificationListEnvelope envelope = this._btx.GetModificationManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{MoRecno}")]
        public SpModification GeModification(int MoRecno)
        {
            return this._btx.GetModificationManager().Get(MoRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpModification SaveModification([FromBody] SpModification spModification)
        {
            this._btx.GetModificationManager().Create(spModification);
            return spModification;
        }
        [HttpPost]
        [Route("Update/")]
        public SpModification UpdateModification([FromBody] SpModification spModification)
        {
            this._btx.GetModificationManager().Update(spModification);
            return spModification;
        }
        [HttpPost]
        [Route("delete/{MoRecno}")]
        public void delete(int MoRecno)
        {
            this._btx.GetModificationManager().Delete(MoRecno);
        }
        [HttpGet("allList")]
        public List<SpModification> GetAllList()
        {
            return this._btx.GetModificationManager().GetAllList();
        }
        [HttpGet("SourceList")]
        public List<SpSoftwareMaster> LinkedMod()
        {
            List<SpSoftwareMaster> envelope = this._btx.GetModificationManager().LinkedMod();
            return envelope;
        }
        [HttpGet("ModificationListByReleaseNo")]
        public ModificationListEnvelope ModificationListByReleaseNo([FromQuery] ModificationListHelper listHelper)
        {
            ModificationListEnvelope envelope = this._btx.GetModificationManager().ModificationListByReleaseNo(listHelper);
            return envelope;
        }
        [HttpPost]
        [Route("saveDescription")]
        public SpModification SaveDescription([FromBody] SpModification spModification)
        {
            this._btx.GetModificationManager().saveDescription(spModification);
            return spModification;
        }
        [HttpGet("ModificationListByProgram")]
        public ModificationListEnvelope ModificationListByProgram([FromQuery] ModificationListHelper listHelper)
        {
            ModificationListEnvelope envelope = this._btx.GetModificationManager().ModificationListByProgram(listHelper);
            return envelope;
        }
        [HttpPost]
        [Route("releaseMgmtEditMod/")]
        public SpModification markApplied([FromBody] SpModification spModification)
        {
            this._btx.GetModificationManager().releaseMgmtEditMod(spModification);
            return spModification;
        }
    }
}
