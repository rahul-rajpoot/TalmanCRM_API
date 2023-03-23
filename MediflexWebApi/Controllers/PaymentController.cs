using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/payment/")]
    [ApiController]
    public class PaymentController : RootApiController
    {
        [HttpGet("list")]
        public PaymentListEnvelope ItemList([FromQuery] PaymentListHelper listHelper)  // paging needed
        {
            PaymentListEnvelope envelope = this._btx.GetPaymentManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{recNo}")]
        public Payment GetPaymentByRecno(int recNo)
        {
            return this._btx.GetPaymentManager().Get(recNo);
        }
    }
}
