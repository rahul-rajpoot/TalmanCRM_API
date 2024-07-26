
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/SrbudgetHour/")]
    [ApiController]
    public class SrbudgetHourController : RootApiController
    {                
        [HttpGet("list")]
        public SrbudgetHourListEnvelope SrbudgetHourList([FromQuery] SrbudgetHourListHelper listHelper)
        {
            SrbudgetHourListEnvelope envelope = this._btx.GetSrbudgetHourManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{msRecno}")]
        public SpSrbudgetHour GetSrbudgetHour(int msRecno)
        {
            return this._btx.GetSrbudgetHourManager().Get(msRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpSrbudgetHour SaveSrbudgetHour([FromBody] SpSrbudgetHour spSrbudgetHour)
        {
            this._btx.GetSrbudgetHourManager().Create(spSrbudgetHour);
            return spSrbudgetHour;
        }
        [HttpPost]
        [Route("Update/")]
        public SpSrbudgetHour UpdateSrbudgetHour([FromBody] SpSrbudgetHour spSrbudgetHour)
        {
            this._btx.GetSrbudgetHourManager().Update(spSrbudgetHour);
            return spSrbudgetHour;
        }
        [HttpGet("GetSrbudgetHourbySrNo/{srRecno}")]
        public List<SpSrbudgetHour> GetSrbudgetHourbySrNo(int srRecno)
        {
            return this._btx.GetSrbudgetHourManager().GetSrbudgetHourbySrNo(srRecno);
        }
    }
}

