using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using MediflexWebApi.Controllers;
using NodaTime;
using DAOTier.Exceptions;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/invoice/")]
    [ApiController]
    public class InvoiceController : RootApiController
    {
        private readonly ILogger<InvoiceController> _logger;

        public InvoiceController(ILogger<InvoiceController> logger)
        {
            _logger = logger;

        }
        [HttpGet("list")]
        public InvoiceListEnvelope InvoiceList([FromQuery] InvoiceListHelper listHelper)  // paging needed
        {
            InvoiceListEnvelope envelope = this._btx.GetInvoiceManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{invoicenumber}")]
        public Invoice GetInvoiceByInvoiceNumber(string invoicenumber)
        {
            return this._btx.GetInvoiceManager().Get(invoicenumber);
        }
        [HttpPost("CreateInvoice")]
        public Invoice CreateInvoice([FromBody] Invoice invoice)
        {
           return  this._btx.GetInvoiceManager().Create(invoice);
        }

        [HttpPost("UpdateInvoice")]
        public void UpdateInvoice([FromBody] Invoice invoice)
        {
            this._btx.GetInvoiceManager().Update(invoice);
        }

        [HttpPost("DeleteSiteInvoice/{invoicenumber}/{status}")]
        public void DeleteSiteInvoice(string invoicenumber, int status)
        {
            this._btx.GetInvoiceManager().DeleteSiteInvoice(invoicenumber, status);
        }

        [HttpPost("CreatePayment")]
        public void CreatePayment([FromBody] Payment payment)
        {
            this._btx.GetInvoiceManager().CreatePayment(payment);
        }

        [Route("ExportDriver/{invoicenumber}")]
        public byte[] ExportDriver(string invoicenumber)
        {
            try
            {
                byte[] bytes = this._btx.GetInvoiceManager().GetInvoiceReport(invoicenumber);
                return bytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Format("Exception occured while Printing qoutes Data - Message: {0}", ex.Message + DateTime.Now));
                _logger.LogError(String.Format("Exception occured while Printing qoutes Data - StackTrace: {0}", ex.StackTrace + DateTime.Now));
            }
            return null;
        }
        [Route("getEMailAttachment/{invoicenumber}")]
        public byte[] GetInvoiceEmailAttachment(string invoicenumber)
        {
            try
            {
                byte[] bytes = this._btx.GetInvoiceManager().GetInvoiceEmailAttachment(invoicenumber);
                return bytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(String.Format("Exception occured while Printing qoutes Data - Message: {0}", ex.Message + DateTime.Now));
                _logger.LogError(String.Format("Exception occured while Printing qoutes Data - StackTrace: {0}", ex.StackTrace + DateTime.Now));
            }
            return null;
        }

        [HttpGet]
        [Route("downloadInvoiceCSVData/{fromDate}/{toDate}")]
        public ErrorMessageException DownloadInvoiceCSVData(DateTime fromDate, DateTime toDate)
        {
            try
            {
                return this._btx.GetInvoiceManager().DownloadInvoiceCSVData(fromDate, toDate);
            }
            catch (Exception ex)
            {
                ErrorMessageException response = new ErrorMessageException();
                PrintingLog printingLog = new PrintingLog();
                printingLog.Path = ex.InnerException.ToString();
                printingLog.Message = ex.Message;
                printingLog.StackTrace = ex.StackTrace;
                printingLog.Time = LocalDateTime.FromDateTime(DateTime.Now);
                // this._btx.GetCrmActivityManager().printlog(printingLog);
                response.errorMsg = ex.InnerException.ToString();
                return response;
            }

        }
    }

}
