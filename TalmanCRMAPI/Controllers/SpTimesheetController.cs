
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Timesheet/")]
    [ApiController]
    public class SpTimesheetController : RootApiController
    {                
        [HttpGet("list")]
        public SpTimesheetListEnvelope timesheetList([FromQuery] SpTimesheetListHelper listHelper)
        {
            SpTimesheetListEnvelope envelope = this._btx.GetSpTimesheetManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{TsRecno}")]
        public SpTimesheet GetSpTimesheet(int TsRecno)
        {
            return this._btx.GetSpTimesheetManager().Get(TsRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpTimesheet Save([FromBody] SpTimesheet spTimesheet)
        {
            this._btx.GetSpTimesheetManager().Create(spTimesheet);
            return spTimesheet;
        }
        [HttpPost]
        [Route("Update/")]
        public SpTimesheet Update([FromBody] SpTimesheet spTimesheet)
        {
            this._btx.GetSpTimesheetManager().Update(spTimesheet);
            return spTimesheet;
        }
        /*[HttpPost]
        [Route("delete/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
        [HttpGet("GetTimesheetListbySrNo/{srNo}")]
        public List<SpTimesheet> GetTimesheetListbySrNo(int srNo)
        {
            return this._btx.GetSpTimesheetManager().GetListBySrNo(srNo);
        }
        [HttpGet("GetTimesheetListbyMoRecno/{MoRecno}")]
        public List<SpTimesheet> GetTimesheetListbyMono(int MoRecno)
        {
            return this._btx.GetSpTimesheetManager().GetListByMono(MoRecno);
        }
    }
}

