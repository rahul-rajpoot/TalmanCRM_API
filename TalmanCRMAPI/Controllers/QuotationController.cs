using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Quotation/")]
    [ApiController]
    public class QuotationController: RootApiController
    {
        [HttpGet("list")]
        public QuotationListEnvelope LocationsList([FromQuery] QuotationListHelper listHelper)
        {
            QuotationListEnvelope envelope = this._btx.GetQuotationManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{RecNo}")]
        public Quotation GetQuotation(int RecNo)
        {
            return this._btx.GetQuotationManager().Get(RecNo);
        }
        [HttpPost]
        [Route("Create/")]
        public Quotation SaveQuotation([FromBody] Quotation quotation)
        {
            this._btx.GetQuotationManager().Create(quotation);
            return quotation;
        }
        [HttpPost]
        [Route("Update/")]
        public Quotation UpdateQuotation([FromBody] Quotation quotation)
        {
            this._btx.GetQuotationManager().Update(quotation);
            return quotation;
        }

    }
}
