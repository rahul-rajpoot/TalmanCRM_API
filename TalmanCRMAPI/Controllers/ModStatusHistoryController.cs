
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/ModStatusHistory/")]
    [ApiController]
    public class ModStatusHistoryController : RootApiController
    {
        [HttpGet("list")]
        public ModStatusHistoryListEnvelope ModStatusHistorysList([FromQuery] ModStatusHistoryListHelper listHelper)
        {
            ModStatusHistoryListEnvelope envelope = this._btx.GetModStatusHistoryManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{MrRecno}")]
        public SpModStatusHistory GetModStatusHistory(int MrRecno)
        {
            return this._btx.GetModStatusHistoryManager().Get(MrRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpModStatusHistory SaveModStatusHistory([FromBody] SpModStatusHistory spModStatusHistory)
        {
            this._btx.GetModStatusHistoryManager().Create(spModStatusHistory);
            return spModStatusHistory;
        }
        [HttpPost]
        [Route("Update/")]
        public SpModStatusHistory UpdateModStatusHistory([FromBody] SpModStatusHistory spModStatusHistory)
        {
            this._btx.GetModStatusHistoryManager().Update(spModStatusHistory);
            return spModStatusHistory;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/

        [HttpGet("getHistoryListByMoRecno/{moRecno}")]
        public List<SpModStatusHistory> getHistoryListByMoRecno(int moRecno)
        {
            return this._btx.GetModStatusHistoryManager().getHistoryListbyMoRecno(moRecno);
        }
    }
}
