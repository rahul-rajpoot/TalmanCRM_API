
using DAOTier.Exceptions;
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
        [HttpGet("GetByMono/{MoNo}")]
        public SpModification GeModification(string MoNo)
        {
            return this._btx.GetModificationManager().GetByMoNo(MoNo);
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
        [HttpGet]
        [Route("PrintReleaseNotes/")]
        public ErrorMessageException PrintReleaseNotes([FromQuery] ModificationListHelper listHelper)
        {
            try
            {
                return this._btx.GetModificationManager().PrintReleaseNotes(listHelper);
            }
            catch (Exception ex)
            {
                ErrorMessageException response = new ErrorMessageException();
                PrintingLog printingLog = new PrintingLog();
                printingLog.Path = ex.InnerException.ToString();
                printingLog.Message = ex.Message;
                printingLog.StackTrace = ex.StackTrace;
                printingLog.Time = DateTime.Now;
                this._btx.GetQuotationManager().printlog(printingLog);
                response.errorMsg = ex.InnerException.ToString();
                return response;
            }
        }
        [HttpPost]
        [Route("changeStatus")]
        public ErrorMessageException changeStatus([FromBody] SpModification spModification)
        {
            return this._btx.GetModificationManager().ChangeStatus(spModification); ;
        }
        [HttpGet("All/list")]
        public ModificationListEnvelope ClientList()
        {
            ModificationListEnvelope envelope = this._btx.GetModificationManager().GetAllDropdownList();
            return envelope;
        }
        [HttpGet("GetTestingVersion/{MoRecNo}")]
        public string GetTestingVersion(int MoRecNo)
        {
            return this._btx.GetModificationManager().GetTestingVersion(MoRecNo);
        }

        //[HttpGet("GetEditAndUpdateData}/{moRecNo}")]
        //public EditAndUpdateDataObject GetEditAndUpdateData(int moRecNo)
        //{
        //    return this._btx.GetModificationManager().GetEditAndUpdateData(moRecNo);
        //}
    }
}
