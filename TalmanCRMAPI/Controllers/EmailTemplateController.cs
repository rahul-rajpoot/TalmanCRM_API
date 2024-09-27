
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
        [Route("MarkEnable/{Id}")]
        public void onMarkEnableEmailTemplate(int Id)
        {
            this._btx.GetEmailTemplateManager().onMarkEnableEmailTemplate(Id);
        }
        [Route("MarkDisabled/{Id}")]
        public void onMarkDisabledEmailTemplate(int Id)
        {
            this._btx.GetEmailTemplateManager().onMarkDisabledEmailTemplate(Id);
        }
        [Route("MarkDefault/{Id}")]
        public void onMarkDefaultEmailTemplate(int Id)
        {
            this._btx.GetEmailTemplateManager().onMarkDefaultEmailTemplate(Id);
        }
    }
}

