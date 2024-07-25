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
        [HttpGet("{InvoiceNumber}")]
        public Invoice GetInvoice(string InvoiceNumber)
        {
            return this._btx.GetInvoiceManager().Get(InvoiceNumber);
        }
        [HttpPost]
        [Route("Create/")]
        public Invoice CreateInvoice([FromBody] Invoice invoice)
        {
            this._btx.GetInvoiceManager().Create(invoice);
            return invoice;
        }
        [HttpPost]
        [Route("Update/")]
        public Invoice UpdateInvoice([FromBody] Invoice invoice)
        {
            this._btx.GetInvoiceManager().Update(invoice);
            return invoice;
        }
    }
}