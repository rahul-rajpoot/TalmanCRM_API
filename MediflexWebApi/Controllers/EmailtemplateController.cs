using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using MediflexWebApi.Controllers;
using DAOTeir.ListEnvelopes;
using DAOTeir.ListHelpers;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/emailtemplate/")]
    [ApiController]
    public class EmailtemplateController : RootApiController
    {
        private readonly ILogger<EmailtemplateController> _logger;

        public EmailtemplateController(ILogger<EmailtemplateController> logger)
        {
            _logger = logger;

        }
        [HttpGet("list")]
        public EmailtemplateGridListEnvelope List([FromQuery] EmailtemplateListHelper listHelper)
        {
            EmailtemplateGridListEnvelope envelope = this._btx.GetEmailtemplateManager().GetGridListEnvelope(listHelper);
            return envelope;
        }

        [HttpPost]
        [Route("saveemailtemplate/")]
        public void saveemailtemplate([FromBody] Emailtemplate emailtemplate)
        {
            this._btx.GetEmailtemplateManager().Create(emailtemplate);
        }

        [HttpPost]
        [Route("updateemailtemplate/")]
        public void updateemailtemplate([FromBody] Emailtemplate emailtemplate)
        {
            this._btx.GetEmailtemplateManager().Update(emailtemplate);
        }

        [HttpGet("emailtemplate/{id}")]
        public Emailtemplate GetEmailTemplateById(long id)
        {
            return this._btx.GetEmailtemplateManager().GetEmailTemplateById(id);
        }

        [HttpGet("emailtemplateVariableByType/{type}")]
        public List<EmailtemplateVariable> GetEmailtemplateVariableByType(string type)
        {
            return this._btx.GetEmailtemplateManager().GetEmailtemplateVariableByType(type);
        }

        [HttpGet("activeEmailtemplate/{type}")]
        public List<Emailtemplate> GetActiveEmailTemplateList(string type)
        {
            return this._btx.GetEmailtemplateManager().GetActiveEmailTemplateList(type);
        }

        [HttpGet("getQuoteEmailWithDefaultValue/{id}/{invoicenumber}")]
        public Emailqueue GetQuoteEmailWithDefaultValue(long id, string invoicenumber)
        {
            return this._btx.GetEmailtemplateManager().GetQuoteEmailWithDefaultValue(id, invoicenumber);
        }

        [HttpPost]
        [Route("saveemailqueque/")]
        public void saveemailqueque([FromBody] Emailqueue emailqueue)
        {
            this._btx.GetEmailtemplateManager().SaveEmailQueque(emailqueue);
        }
    }

}
