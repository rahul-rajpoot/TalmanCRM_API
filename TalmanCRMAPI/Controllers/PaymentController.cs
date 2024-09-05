
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TalmanCRMAPI.Controllers;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Payment/")]
    [ApiController]
    public class PaymentController : RootApiController
    {
        [HttpGet("list")]
        public PaymentListEnvelope StaffsList([FromQuery] PaymentListHelper listHelper)
        {
            PaymentListEnvelope envelope = this._btx.GetPaymentManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{recNo}")]
        public Payment GetPaymentByRecno(int recNo)
        {
            return this._btx.GetPaymentManager().Get(recNo);
        }
        [HttpPost]
        [Route("Create/")]
        public Payment SavePayment([FromBody] Payment payment)
        {
            this._btx.GetPaymentManager().Create(payment);
            return payment;
        }
        [HttpPost("DeletePayment/{recno}")]
        public void DeletePayment(int recno)
        {
            this._btx.GetPaymentManager().DeletePayment(recno);
        }
    }
}

