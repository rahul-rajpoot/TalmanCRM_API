
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/StagingSupportEmail/")]
    [ApiController]
    public class StagingSupportEmailController : RootApiController
    {                
        [HttpGet("list")]
        public StagingSupportEmailListEnvelope stagingsupportemailList([FromQuery] StagingSupportEmailListHelper listHelper)
        {
            StagingSupportEmailListEnvelope envelope = this._btx.GetStagingSupportEmailManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpPost]
        [Route("Update/")]
        public StagingSupportEmail Update([FromBody] StagingSupportEmail StagingSupportEmail)
        {
            this._btx.GetStagingSupportEmailManager().Update(StagingSupportEmail);
            return StagingSupportEmail;
        }

        [HttpPost]
        [Route("delete/{id}")]
        public void delete(int id)
        {
            this._btx.GetStagingSupportEmailManager().Delete(id);
        }

        [HttpPost]
        [Route("DiscardEmail/{id}/{status}")]
        public void changeStatusDiscardEmail(int id,int status)
        {
            this._btx.GetStagingSupportEmailManager().changeStatusDiscardEmail(id,status);
        }
    }
}

