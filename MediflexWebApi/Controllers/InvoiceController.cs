using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using MediflexWebApi.Controllers;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/invoice/")]
    [ApiController]
    public class InvoiceController : RootApiController
    {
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
        public void CreateInvoice([FromBody] Invoice invoice)
        {
            this._btx.GetInvoiceManager().Create(invoice);
        }

        [HttpPost("UpdateInvoice")]
        public void UpdateInvoice([FromBody] Invoice invoice)
        {
            this._btx.GetInvoiceManager().Update(invoice);
        }

        [HttpPost("DeleteSiteInvoice/{invoicenumber}")]
        public void DeleteSiteInvoice(string invoicenumber)
        {
            this._btx.GetInvoiceManager().DeleteSiteInvoice(invoicenumber);
        }

        [HttpPost("CreatePayment")]
        public void CreatePayment([FromBody] Payment payment)
        {
            this._btx.GetInvoiceManager().CreatePayment(payment);
        }

        [HttpGet]
        [Route("ExportDriver/{invoicenumber}")]
        public ActionResult ExportDriver(string invoicenumber)
        {
            byte[] bytes = this._btx.GetInvoiceManager().GetInvoiceReport(invoicenumber);
            string filePath = "temp/FileBodyForDownload.txt";
            System.IO.File.WriteAllBytes(Path.GetFullPath(filePath), bytes);
            byte[] bytes1 = (byte[])System.IO.File.ReadAllBytes(Path.GetFullPath(filePath));
            return File(
            bytes1,
            "application/pdf",
            invoicenumber + ".pdf");

        }
    }

}
