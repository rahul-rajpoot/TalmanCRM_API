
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
        public Emailtemplate GetEmailTemplateListByid(int id)
        {
            return this._btx.GetEmailTemplateManager().Get(id);
        }
        [HttpPost]
        [Route("Create/")]
        public Emailtemplate saveEmailTemplate([FromBody] Emailtemplate emailtemplate)
        {
            this._btx.GetEmailTemplateManager().Create(emailtemplate);
            return emailtemplate;
        }

        [HttpPost]
        [Route("delete/{id}")]
        public void delete(int id)
        {
            this._btx.GetEmailTemplateManager().Delete(id);
        }
    }
}

