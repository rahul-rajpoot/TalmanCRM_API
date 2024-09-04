using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/invoicepayment/")]
    [ApiController]
    public class InvoicePaymentController : RootApiController
    {
        [HttpGet("list")]
        public InvoicePaymentListEnvelope ItemList([FromQuery] InvoicePaymentListHelper listHelper)  // paging needed
        {
            InvoicePaymentListEnvelope envelope = this._btx.GetInvoicePaymentManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{recNo}")]
        public InvoicePayment GetInvoicePaymentByRecno(int recNo)
        {
            return this._btx.GetInvoicePaymentManager().Get(recNo);
        }
        [HttpPost("CreatePayment")]
        public Payment CreatePayment([FromBody] Payment payment)
        {
            this._btx.GetPaymentManager().Create(payment);
            return payment;
        }
    }
}
