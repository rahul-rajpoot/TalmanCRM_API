
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Invoice/")]
    [ApiController]
    public class InvoiceController : RootApiController
    {                
        [HttpGet("list")]
        public InvoiceListEnvelope InvoiceList([FromQuery] InvoiceListHelper listHelper)
        {
            InvoiceListEnvelope envelope = this._btx.GetInvoiceManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{InRecno}")]
        public SpInvoice GetInvoice(int InRecno)
        {
            return this._btx.GetInvoiceManager().Get(InRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpInvoice CreateInvoice([FromBody] SpInvoice spInvoice)
        {
            this._btx.GetInvoiceManager().Create(spInvoice);
            return spInvoice;
        }
        [HttpPost]
        [Route("Update/")]
        public SpInvoice UpdateInvoice([FromBody] SpInvoice spInvoice)
        {
            this._btx.GetInvoiceManager().Update(spInvoice);
            return spInvoice;
        }
    }
}

