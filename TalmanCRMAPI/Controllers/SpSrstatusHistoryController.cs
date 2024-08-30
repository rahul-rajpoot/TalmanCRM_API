
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/SpSrstatusHistory/")]
    [ApiController]
    public class SpSrstatusHistoryController : RootApiController
    {
        [HttpGet("list")]
        public SpSrstatusHistoryListEnvelope SpSrstatusHistoryList([FromQuery] SpSrstatusHistoryListHelper listHelper)
        {
            SpSrstatusHistoryListEnvelope envelope = this._btx.GetSpSrstatusHistoryManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{MrRecno}")]
        public SpSrstatusHistory GetSpSrstatusHistory(int srRecno)
        {
            return this._btx.GetSpSrstatusHistoryManager().Get(srRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpSrstatusHistory SaveSpSrstatusHistory([FromBody] SpSrstatusHistory spSrstatusHistory)
        {
            this._btx.GetSpSrstatusHistoryManager().Create(spSrstatusHistory);
            return spSrstatusHistory;
        }
        [HttpPost]
        [Route("Update/")]
        public SpSrstatusHistory Update([FromBody] SpSrstatusHistory spSrstatusHistory)
        {
            this._btx.GetSpSrstatusHistoryManager().Update(spSrstatusHistory);
            return spSrstatusHistory;
        }
        [HttpGet("getHistoryListBySRRecno/{srRecno}")]
        public List<SpSrstatusHistory> getHistoryListByMoRecno(int srRecno)
        {
            return this._btx.GetSpSrstatusHistoryManager().getHistoryListbySRRecno(srRecno);
        }
    }
}
