
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NodaTime;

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
        [HttpGet("{InRecno}")]
        public SpInvoice GetInvoice(int InRecno)
        {
            return this._btx.GetInvoiceManager().Get(InRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpInvoice CreateInvoice([FromBody] SpInvoice spInvoice)
        {
            this._btx.GetInvoiceManager().Create(spInvoice);
            return spInvoice;
        }
        [HttpPost]
        [Route("Update/")]
        public SpInvoice UpdateInvoice([FromBody] SpInvoice spInvoice)
        {
            this._btx.GetInvoiceManager().Update(spInvoice);
            return spInvoice;
        }
        [HttpGet]
        [Route("PrintInvoice/{inRecno}")]
        public ErrorMessageException PrintInvoice(int inRecno, [FromQuery] InvoiceListHelper listHelper)
        {
            try
            {
                listHelper.InRecno = inRecno;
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
    }
}

