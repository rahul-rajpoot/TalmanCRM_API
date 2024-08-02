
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

        [HttpPost]
        [Route("changeStatusInSetup/{recNo}")]
        public void changeStatusInSetup(int recNo)
        {
            this._btx.GetAspUserManager().changeStatusInSetup(recNo);
        }
        [HttpPost]
        [Route("changeStatusActive/{recNo}")]
        public void changeStatusActive(int recNo)
        {
            this._btx.GetAspUserManager().changeStatusActive(recNo);
        }
        [HttpPost]
        [Route("changeStatusDeleted/{recNo}")]
        public void changeStatusDeleted(int recNo)
        {
            this._btx.GetAspUserManager().changeStatusDeleted(recNo);
        }

        [HttpPost]
        [Route("addMultipleUser/")]
        public SpContract saveCargo([FromBody] SpContract contract)
        {
            this._btx.GetAspUserManager().CreateMultipleUser(contract);
            return contract;
        }
    }
}
