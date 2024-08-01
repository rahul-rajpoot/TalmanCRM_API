using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/InvoiceItem/")]
    [ApiController]
    public class InvoiceItemController : RootApiController
    {
        [HttpGet("list")]
        public InvoiceItemListEnvelope InvoiceItemList([FromQuery] InvoiceItemListHelper listHelper)
        {
            InvoiceItemListEnvelope envelope = this._btx.GetInvoiceItemManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{InvoiceNumber}")]
        public InvoiceItem GetInvoiceItem(string InvoiceNumber)
        {
            return this._btx.GetInvoiceItemManager().Get(InvoiceNumber);
        }
        [HttpPost]
        [Route("Create/")]
        public InvoiceItem CreateInvoiceItem([FromBody] InvoiceItem invoiceItem)
        {
            this._btx.GetInvoiceItemManager().Create(invoiceItem);
            return invoiceItem;
        }
        [HttpPost]
        [Route("Update/")]
        public InvoiceItem UpdateInvoiceItem([FromBody] InvoiceItem invoiceItem)
        {
            this._btx.GetInvoiceItemManager().Update(invoiceItem);
            return invoiceItem;
        }
        [HttpPost]
        [Route("DeleteItems/{id}")]
        public void deleteInvoiceItem(int id)
        {
            this._btx.GetInvoiceItemManager().Delete(id);
        }
        /*[HttpGet]
        [Route("PrintInvoiceItem/{InvoiceItemNumber}")]
        public ErrorMessageException PrintInvoiceItem(string InvoiceItemNumber, [FromQuery] InvoiceItemListHelper listHelper)
        {
            try
            {
                listHelper.InvoiceItemNumber = InvoiceItemNumber;
                return this._btx.GetInvoiceItemManager().PrintInvoiceItem(listHelper);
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
        }*/
    }
}