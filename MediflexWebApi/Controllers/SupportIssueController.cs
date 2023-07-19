using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/supportissue/")]
    [ApiController]
    public class SupportIssueController : RootApiController
    {
        [HttpGet("list")]
        public SupportIssueListEnvelope SupportIssueList([FromQuery] SupportIssueListHelper listHelper)  // paging needed
        {
            SupportIssueListEnvelope envelope = this._btx.GetSupportIssueManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{recno}")]
        public Supportissue GetSupportIssueByRecno(int recno)
        {
            return this._btx.GetSupportIssueManager().Get(recno);
        }
        [HttpPost("Create")]
        public void CreateSupportissue([FromBody] Supportissue supportissue)
        {
            this._btx.GetSupportIssueManager().Create(supportissue);
        }

        [HttpGet]
        [Route("GetIssueNotesList/{orderBy}/{supportRecno}")]
        public List<SupportNote> GetIssueNotesList(string orderBy, long supportRecno)
        {
            return this._btx.GetSupportIssueManager().GetIssueNotesList(orderBy, supportRecno);
        }
        [HttpPost]
        [Route("SaveIssueNotes/")]
        public void SaveIssueNotes([FromBody] SupportNote supportNote)
        {
            this._btx.GetSupportIssueManager().supportNote(supportNote);
        }
        [HttpPost]
        [Route("DeleteIssueNotesByRecNo/{recNo}")]
        public void DeleteIssueNotesByRecNo(int recNo)
        {
            this._btx.GetSupportIssueManager().DeleteIssueNotesByRecNo(recNo);
        }

        [HttpGet]
        [Route("GetIssueTimeLineLogList/{masterRecNo}/{subMasterRecNo}")]
        public List<SupportIssueTimelineLog> GetIssueTimeLineLogList(long masterRecNo, long subMasterRecNo)
        {
            return this._btx.GetSupportIssueManager().GetIssueTimeLineLogList(masterRecNo, subMasterRecNo);
        }

        [HttpPost]
        [Route("changeSupportIssueStatus/{recno}/{status}")]
        public void changeSupportIssueStatus(int recno, string status)
        {
            this._btx.GetSupportIssueManager().changeSupportIssueStatus(recno, status);
        }

        [HttpPost("DeleteSiteSupport/{recno}")]
        public void DeleteSiteSupport(int recno)
        {
            this._btx.GetSupportIssueManager().DeleteSiteSupport(recno);
        }
        [HttpGet]
        [Route("GetUserList/")]
        public List<Login> GetUserList()
        {
            return this._btx.GetLoginManager().GetUserList();
        }
    }
}
