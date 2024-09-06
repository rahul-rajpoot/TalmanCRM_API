
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Dashboard/")]
    [ApiController]
    public class DashboardController : RootApiController
    {                
        [HttpGet("SRlist")]
        public SupportRequestsListEnvelope SRlistList([FromQuery] SupportRequestsListHelper listHelper)
        {
            SupportRequestsListEnvelope envelope = this._btx.GetSupportRequestsManager().GetSRListForDashbord(listHelper);
            return envelope;
        }

        [HttpGet("GetDashBoardTimesheetListbySrNo/{srNo}")]
        public List<timeSheetHourForDashboard> GetTimesheetListbySrNo(int srNo)
        {
            return this._btx.GetSpTimesheetManager().GetListForDashboardBySrNo(srNo);
        }
        [HttpGet("GetDashBoardTimesheetListbyMoRecno/{MoRecno}")]
        public List<SpTimesheet> GetTimesheetListbyMono(int MoRecno)
        {
            return this._btx.GetSpTimesheetManager().GetListByMono(MoRecno);
        }
    } 
}

