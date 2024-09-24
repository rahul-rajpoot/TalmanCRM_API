using DAOTier.Exceptions;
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
        [HttpGet]
        [Route("PrintInvoice/{InvoiceNumber}")]
        public ErrorMessageException PrintInvoice(string InvoiceNumber, [FromQuery] InvoiceListHelper listHelper)
        {
            try
            {
                listHelper.InvoiceNumber = InvoiceNumber;
                return this._btx.GetInvoiceManager().PrintInvoice(listHelper);
            }
            catch (Exception ex)
            { 
                ErrorMessageException response = new ErrorMessageException();
                PrintingLog printingLog = new PrintingLog();
                printingLog.Path = ex.InnerException.ToString();
                printingLog.Message = ex.Message;
                printingLog.StackTrace = ex.StackTrace;
                printingLog.Time = DateTime.Now;
                this._btx.GetQuotationManager().printlog(printingLog);
                response.errorMsg = ex.InnerException.ToString();
                return response;
            }
        }
        [HttpGet("getInvoiceBymoRecnoList/{moRecno}")]
        public List<Invoice> getInvoiceBymoRecnoList(int moRecno)
        {
            return this._btx.GetInvoiceManager().GetInvoiceListByMoRecno(moRecno);
        }
        [HttpPost("onMarkReviewCompleted/{id}")]
        public void onMarkReviewCompleted(string id)
        {
            this._btx.GetInvoiceManager().onMarkReviewCompleted(id);
        }
    }
}