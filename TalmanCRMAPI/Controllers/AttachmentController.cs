
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Attachment/")]
    [ApiController]
    public class AttachmentController : RootApiController
    {                
        [HttpGet("list")]
        public AttachmentListEnvelope AttachmentList([FromQuery] AttachmentListHelper listHelper)
        {
            AttachmentListEnvelope envelope = this._btx.GetAttachmentManager().GetListEnvelope(listHelper);
            return envelope;
        }

        [HttpGet("Filteredlist")]
        public FilterAttachmentListEnvelope FilteredAttachmentList([FromQuery] AttachmentListHelper listHelper)
        {
            FilterAttachmentListEnvelope envelope = this._btx.GetAttachmentManager().GetFilterListEnvelope(listHelper);
            return envelope;
        }

        [HttpGet("{AtRecno}")]
        public SpAttachment GetApplication(int AtRecno)
        {
            return this._btx.GetAttachmentManager().Get(AtRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpAttachment SaveApplication([FromBody] SpAttachment spAttachment)
        {
            this._btx.GetAttachmentManager().Create(spAttachment);
            return spAttachment;
        }
        [HttpPost]
        [Route("Update/")]
        public SpAttachment UpdateApplication([FromBody] SpAttachment spAttachment)
        {
            this._btx.GetAttachmentManager().Update(spAttachment);
            return spAttachment;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/

        [HttpGet("getSRAttachmentList/{srNo}")]
        public List<SpAttachment> getSRAttachmentList(int srNo)
        {
            return this._btx.GetAttachmentManager().GetListBySrNo(srNo);
        }
    }
}

