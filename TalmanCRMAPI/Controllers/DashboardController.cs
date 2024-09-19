
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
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

        [HttpPost("GetDashBoardTimesheetList/{customDate}")]
        public List<timeSheetHourForDashboard> GetTimesheetListbySrNo(string customDate)
        {
            customDate = customDate.Replace("$","/");
            return this._btx.GetSpTimesheetManager().GetListForDashboardBySrNo(Convert.ToDateTime(customDate));
        }

        [HttpGet("SROpenVsClosed/{clientRecNo}")]
        public string GetDashboardDataForSROpenVsClosed(string clientRecNo)
        {
            return this._btx.GetSupportRequestsManager().GetDashboardDataForSROpenVsClosed(clientRecNo);
        }
    } 
}

