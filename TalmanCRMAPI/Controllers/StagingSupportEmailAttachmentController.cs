
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/StagingSupportEmailAttachment/")]
    [ApiController]
    public class StagingSupportEmailAttachmentController : RootApiController
    {                
        [HttpGet("list")]
        public StagingSupportEmailAttachmentListEnvelope stagingsupportemailList([FromQuery] StagingSupportEmailAttachmentListHelper listHelper)
        {
            StagingSupportEmailAttachmentListEnvelope envelope = this._btx.GetStagingSupportEmailAttachmentManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{Id}")]
        public StagingSupportEmailAttachment GetStagingSupportEmailAttachment(int Id)
        {
            return this._btx.GetStagingSupportEmailAttachmentManager().Get(Id);
        }
        //[HttpPost]
        //[Route("Create/")]
        //public StagingSupportEmail Save([FromBody] StagingSupportEmail StagingSupportEmail)
        //{
        //    this._btx.GetStagingEmailManager().Create(StagingSupportEmail);
        //    return StagingSupportEmail;
        //}
        //[HttpPost]
        //[Route("Update/")]
        //public StagingSupportEmailAttachment Update([FromBody] StagingSupportEmailAttachment StagingSupportEmailAttachment)
        //{
        //    this._btx.GetStagingSupportEmailAttachmentManager().Update(StagingSupportEmailAttachment);
        //    return StagingSupportEmailAttachment;
        //}

        //[HttpPost]
        //[Route("delete/{id}")]
        //public void delete(int id)
        //{
        //    this._btx.GetStagingSupportEmailManager().Delete(id);
        //}

        //[HttpPost]
        //[Route("DiscardEmail/{id}")]
        //public void changeStatusDiscardEmail(int id)
        //{
        //    this._btx.GetStagingSupportEmailManager().changeStatusDiscardEmail(id);
        //}

        //[HttpGet("Major/list")]
        //public MajorReleaseListEnvelope MajorReleaseList()
        //{
        //    MajorReleaseListEnvelope envelope = this._btx.GetMajorReleaseManager().GetDropdownList();
        //    return envelope;
        //}

        /*[HttpPost]
        [Route("delete/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
        //[HttpGet("GetTimesheetListbySrNo/{srNo}")]
        //public List<SpTimesheet> GetTimesheetListbySrNo(int srNo)
        //{
        //    return this._btx.GetSpTimesheetManager().GetListBySrNo(srNo);
        //}
        //[HttpGet("GetTimesheetListbyMoRecno/{MoRecno}")]
        //public List<SpTimesheet> GetTimesheetListbyMono(int MoRecno)
        //{
        //    return this._btx.GetSpTimesheetManager().GetListByMono(MoRecno);
        //}
        [HttpGet("getSEAttachmentList/{id}")]
        public List<StagingSupportEmailAttachment> getSEAttachmentList(int id)
        {
            return this._btx.GetStagingSupportEmailAttachmentManager().GetListByid(id);
        }

    }
}

