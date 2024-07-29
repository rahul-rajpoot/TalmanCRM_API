
using DAOTeir.ListHelpers;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/AspUser/")]
    [ApiController]
    public class AspUserController : RootApiController
    {
        [HttpGet("list")]
        public AspUserListEnvelope LocationsList([FromQuery] AspUserListHelper listHelper)
        {
            AspUserListEnvelope envelope = this._btx.GetAspUserManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{RecNo}")]
        public AspUser GetClint(int RecNo)
        {
            return this._btx.GetAspUserManager().Get(RecNo);
        }
        [HttpPost]
        [Route("Create/")]
        public AspUser saveCargo([FromBody] AspUser aspUser)
        {
            this._btx.GetAspUserManager().Create(aspUser);
            return aspUser;
        }
        
        [HttpPost("Update")]
        public void Update([FromBody] AspUser aspUser)
        {
            this._btx.GetAspUserManager().Update(aspUser);
        }
       
       
    }
}

