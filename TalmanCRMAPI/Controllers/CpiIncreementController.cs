
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/CpiIncreement/")]
    [ApiController]
    public class CpiIncreementController : RootApiController
    {                
        [HttpGet("list")]
        public CpiIncreementListEnvelope UsersList([FromQuery] CpiIncreementListHelper listHelper)
        {
            CpiIncreementListEnvelope envelope = this._btx.GetCpiIncreementManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("GetAllList")]
        public CpiIncreementListEnvelope GetAllList([FromQuery] CpiIncreementListHelper listHelper)
        {
            CpiIncreementListEnvelope envelope = this._btx.GetCpiIncreementManager().GetAllList(listHelper);
            return envelope;
        }
        [HttpGet("{Recno}")]
        public CpiIncreement GetCpiIncreement(int Recno)
        {
            return this._btx.GetCpiIncreementManager().Get(Recno);
        }
        [HttpPost]
        [Route("Create/")]
        public CpiIncreement SaveCpiIncreement([FromBody] CpiIncreement cpiIncreement)
        {
            this._btx.GetCpiIncreementManager().Create(cpiIncreement);
            return cpiIncreement;
        }
        [HttpPost]
        [Route("Update/")]
        public CpiIncreement UpdateCpiIncreement([FromBody] CpiIncreement cpiIncreement)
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

