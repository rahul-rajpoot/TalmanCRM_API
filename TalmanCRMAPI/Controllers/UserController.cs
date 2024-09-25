
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/User/")]
    [ApiController]
    public class UserController : RootApiController
    {                
        [HttpGet("list")]
        public UserListEnvelope UsersList([FromQuery] UserListHelper listHelper)
        {
            UserListEnvelope envelope = this._btx.GetSpUserTablesManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("GetAllList")]
        public UserListEnvelope GetAllList([FromQuery] UserListHelper listHelper)
        {
            UserListEnvelope envelope = this._btx.GetSpUserTablesManager().GetAllList(listHelper);
            return envelope;
        }
        [HttpGet("{UtRecno}")]
        public SpUserTable Getuser(int UtRecno)
        {
            return this._btx.GetSpUserTablesManager().Get(UtRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpUserTable SaveUser([FromBody] SpUserTable spUser)
        {
            this._btx.GetSpUserTablesManager().Create(spUser);
            return spUser;
        }
        [HttpPost]
        [Route("Update/")]
        public SpUserTable UpdateUser([FromBody] SpUserTable spUser)
        {
            this._btx.GetSpUserTablesManager().Update(spUser);
            return spUser;
        }
        [HttpPost]
        [Route("DeleteUser/{utRecno}")]
        public void deleteUser(int utRecno)
        {
            this._btx.GetSpUserTablesManager().Delete(utRecno);
        }
        [HttpGet("User/list")]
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
        }

        [Route("Inactive/{UtRecno}")]
        public void onInactiveUserTable(int UtRecno)
        {
            this._btx.GetSpUserTablesManager().onInactiveUserTable(UtRecno);
        }

        [Route("Active/{UtRecno}")]
        public void onActiveUserTable(int UtRecno)
        {
            this._btx.GetSpUserTablesManager().onActiveUserTable(UtRecno);
        }
        [HttpGet("All/list")]
        public UserListEnvelope UserAllList()
        {
            UserListEnvelope envelope = this._btx.GetSpUserTablesManager().GetDropdownTypeList();
            return envelope;
        }
    }
}

