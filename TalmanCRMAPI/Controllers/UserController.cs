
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
        public SpUserTable UpdateUser([FromBody] SpUserTable cargo)
        {
            this._btx.GetSpUserTablesManager().Update(cargo);
            return cargo;
        }
        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/
    }
}

