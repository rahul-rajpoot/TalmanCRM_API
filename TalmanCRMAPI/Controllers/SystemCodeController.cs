
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/SystemCode/")]
    [ApiController]
    public class SystemCodeController : RootApiController
    {                
        [HttpGet("list")]
        public SystemCodeListEnvelope SystemCodeList([FromQuery] SystemCodeListHelper listHelper)
        {
            SystemCodeListEnvelope envelope = this._btx.GetSystemCodeManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{CsRecno}")]
        public SpClientSystem GetSystemCode(int CsRecno)
        {
            return this._btx.GetSystemCodeManager().Get(CsRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public ErrorMessageException SaveSystemCode([FromBody] SpClientSystem CsRecno)
        {
            return this._btx.GetSystemCodeManager().Create(CsRecno);             
        }
        [HttpPost]
        [Route("Update/")]
        public SpClientSystem UpdateSystemCode([FromBody] SpClientSystem CsRecno)
        {
            this._btx.GetSystemCodeManager().Update(CsRecno);
            return CsRecno;
        }
        [HttpPost]
        [Route("Delete/{CsRecno}")]
        public void delete(int CsRecno)
        {
            this._btx.GetSystemCodeManager().Delete(CsRecno);
        }
        [HttpGet("Application/list")]
        public ApplicationListEnvelope ApplicationList()
        {
            ApplicationListEnvelope envelope = this._btx.GetApplicationManager().GetDropdownList();
            return envelope;
        }
    }
}

