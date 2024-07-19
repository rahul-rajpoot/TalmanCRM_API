using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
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

    }
}
