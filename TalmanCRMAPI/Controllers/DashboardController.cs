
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

        [HttpPost("GetDashBoardTimesheetList/{date}")]
        public List<timeSheetHourForDashboard> GetTimesheetListbySrNo(DateTime date)
        {
            return this._btx.GetSpTimesheetManager().GetListForDashboardBySrNo(date);
        }
    } 
}

