
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/StagingSupportEmail/")]
    [ApiController]
    public class StagingSupportEmailController : RootApiController
    {                
        [HttpGet("list")]
        public StagingSupportEmailListEnvelope stagingsupportemailList([FromQuery] StagingSupportEmailListHelper listHelper)
        {
            StagingSupportEmailListEnvelope envelope = this._btx.GetStagingSupportEmailManager().GetListEnvelope(listHelper);
            return envelope;
        }
        //[HttpGet("{Id}")]
        //public StagingSupportEmail GetStagingSupportEmail(int Id)
        //{
        //    return this._btx.GetStagingEmailManager().Get(Id);
        //}
        //[HttpPost]
        //[Route("Create/")]
        //public StagingSupportEmail Save([FromBody] StagingSupportEmail StagingSupportEmail)
        //{
        //    this._btx.GetStagingEmailManager().Create(StagingSupportEmail);
        //    return StagingSupportEmail;
        //}
        [HttpPost]
        [Route("Update/")]
        public StagingSupportEmail Update([FromBody] StagingSupportEmail StagingSupportEmail)
        {
            this._btx.GetStagingSupportEmailManager().Update(StagingSupportEmail);
            return StagingSupportEmail;
        }

        [HttpPost]
        [Route("delete/{id}")]
        public void delete(int id)
        {
            this._btx.GetStagingSupportEmailManager().Delete(id);
        }

        [HttpPost]
        [Route("DiscardEmail/{id}/{status}")]
        public void changeStatusDiscardEmail(int id,int status)
        {
            this._btx.GetStagingSupportEmailManager().changeStatusDiscardEmail(id,status);
        }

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
    }
}

