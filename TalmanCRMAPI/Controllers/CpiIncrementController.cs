
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/CpiIncrement/")]
    [ApiController]
    public class CpiIncrementController : RootApiController
    {                
        [HttpGet("list")]
        public CpiIncrementListEnvelope UsersList([FromQuery] CpiIncrementListHelper listHelper)
        {
            CpiIncrementListEnvelope envelope = this._btx.GetCpiIncreementManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("GetAllList")]
        public CpiIncrementListEnvelope GetAllList([FromQuery] CpiIncrementListHelper listHelper)
        {
            CpiIncrementListEnvelope envelope = this._btx.GetCpiIncreementManager().GetAllList(listHelper);
            return envelope;
        }
        [HttpGet("{RecNo}")]
        public CpiIncrement GetCpiIncreement(int RecNo)
        {
            return this._btx.GetCpiIncreementManager().Get(RecNo);
        }
        [HttpPost]
        [Route("Create/")]
        public ErrorMessageException SaveCpiIncreement([FromBody] CpiIncrement cpiIncreement)
        {
            return this._btx.GetCpiIncreementManager().Create(cpiIncreement);
        }
        [HttpPost]
        [Route("Update/")]
        public CpiIncrement UpdateCpiIncreement([FromBody] CpiIncrement cpiIncreement)
        {
            this._btx.GetCpiIncreementManager().Update(cpiIncreement);
            return cpiIncreement;
        }
        [HttpPost]
        [Route("Delete/{RecNo}")]
        public void deleteCpiIncreement(int RecNo)
        {
            this._btx.GetCpiIncreementManager().Delete(RecNo);
        }
        /*[HttpGet("User/list")]
        public UserListEnvelope ReasonList()
        {
            UserListEnvelope envelope = this._btx.GetSpUserTablesManager().GetDropdownList();
            return envelope;
        }
        [HttpGet("budgetTupeList")]
        public UserListEnvelope budgetTupeList()
        {
            UserListEnvelope envelope = this._btx.GetSpUserTablesManager().GetBudgetTupeList();
            return envelope;
        }*/
    }
}

