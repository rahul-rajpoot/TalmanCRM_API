
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/EmailTemplate/")]
    [ApiController]
    public class EmailTemplateController : RootApiController
    {
        [HttpGet("list")]
        public EmailTemplateListEnvelope EmailTemplateList([FromQuery] EmailTemplateListHelper listHelper)
        {
            EmailTemplateListEnvelope envelope = this._btx.GetEmailTemplateManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{Id}")]
        public Emailtemplate GetEmailTemplateListByid(int Id)
        {
            return this._btx.GetEmailTemplateManager().Get(Id);
        }
        [HttpPost]
        [Route("Create/")]
        public Emailtemplate saveEmailTemplate([FromBody] Emailtemplate emailtemplate)
        {
            this._btx.GetEmailTemplateManager().Create(emailtemplate);
            return emailtemplate;
        }
        [HttpPost]
        [Route("Update/")]
        public Emailtemplate updateEmailTemplate([FromBody] Emailtemplate emailtemplate)
        {
            this._btx.GetEmailTemplateManager().Update(emailtemplate);
            return emailtemplate;
        }

        [HttpPost]
        [Route("delete/{id}")]
        public void delete(int id)
        {
            this._btx.GetEmailTemplateManager().Delete(id);
        }
        //[HttpGet("{RsRecno}")]
        //public Emailtemplate GetEmailtemplate(int RsRecno)
        //{
        //    return this._btx.GetEmailTemplateManager().Get(RsRecno);
        //}
    }
}

