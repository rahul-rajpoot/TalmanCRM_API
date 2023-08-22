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
        [HttpPost("CreatePayment")]
        public Payment CreatePayment([FromBody] Payment payment)
         {
            this._btx.GetPaymentManager().Create(payment);
            return payment;
        }
        [HttpPost("UpdatePayment")]
        public void UpdatePayment([FromBody] Payment payment)
        {
            this._btx.GetPaymentManager().Update(payment);
        }

        [HttpPost("DeletePayment/{recno}")]
        public void DeletePayment(int recno)
        {
            this._btx.GetPaymentManager().DeletePayment(recno);
        }
    }
}
