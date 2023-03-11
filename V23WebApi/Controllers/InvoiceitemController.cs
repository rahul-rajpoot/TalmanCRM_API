using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/invoiceitem/")]
    [ApiController]
    public class InvoiceitemController : RootApiController
    {
        [HttpGet("list")]
        public InvoiceItemListEnvelope ItemList([FromQuery] InvoiceItemListHelper listHelper)  // paging needed
        {
            InvoiceItemListEnvelope envelope = this._btx.GetInvoiceItemManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{recNo}")]
        public Invoiceitem GetInvoiceItemByRecno(int recNo)
        {
            return this._btx.GetInvoiceItemManager().Get(recNo);
        }
    }
}
