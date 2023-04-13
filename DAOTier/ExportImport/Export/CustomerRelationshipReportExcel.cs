
using System.IO;
using System.Numerics;
using System.Text;
using System.Xml.Linq;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using NetTopologySuite.Mathematics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Edi.DataAccessLayer
{
    public class CustomerRelationshipReportExcel : PdfPageEventHelper
    {
        private localdbContext _ctx;

        public CustomerRelationshipReportExcel(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        #region Declaration
        public int _totalColumn = 5;
        public int _totalMinutesColumn = 2;
        public int _totalMeetingColumn = 2;

        public Document _document;
        public PdfPTable _pdfTable = new PdfPTable(3);
        public PdfPTable _pdfItemTable = new PdfPTable(5);
        public PdfPTable _pdfPaymentTable = new PdfPTable(5);
        public PdfPTable _pdfSubtotalTable = new PdfPTable(3);
        public PdfPTable _pdfTotalTable = new PdfPTable(3);
        public PdfPTable _pdfAddressTable = new PdfPTable(4);
        public PdfPTable _pdfCompAddressTable = new PdfPTable(2);
        public PdfPTable _pdfBankDetailTable = new PdfPTable(3);


        public PdfPCell _pdfPCell;
        public PdfPCell _pdfMinutesPCell;
        public PdfPCell _pdfMeetingPCell;

        public MemoryStream _memoryStream = new MemoryStream();

        #endregion
        public byte[] ExecuteInvoicePdf(string data)
        {
            #region
            _document = new Document(PageSize.A4, 35f, 35f, 35f, 35f);
            _document.SetPageSize(PageSize.A4);
            //  _document.SetMargins(10f,10f, 1f, 1f);
            PdfPCell _pdfMinutesPCell = new PdfPCell(new Phrase("red cell"));
            _pdfMinutesPCell.BackgroundColor = BaseColor.Red;
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);

            _document.Open();
            _pdfTable.WidthPercentage = 100;
            _pdfItemTable.WidthPercentage = 100;
            _pdfPaymentTable.WidthPercentage = 100;
            _pdfSubtotalTable.WidthPercentage = 100;
            _pdfTotalTable.WidthPercentage = 100;
            _pdfAddressTable.WidthPercentage = 100;
            _pdfCompAddressTable.WidthPercentage = 100;
            _pdfBankDetailTable.WidthPercentage = 100;


            _pdfTable.SetWidths(new float[] {50f, 17f, 20f });
            _pdfItemTable.SetWidths(new float[] {50f, 11f, 11f, 11f, 11f });
            _pdfPaymentTable.SetWidths(new float[] { 20f, 70f, 1f, 22f, 22f });
            _pdfSubtotalTable.SetWidths(new float[] {67f, 22f, 22f });
            _pdfTotalTable.SetWidths(new float[] { 67f, 22f, 22f });
            _pdfAddressTable.SetWidths(new float[] { 50f, 50f, 22f, 40f });
            _pdfCompAddressTable.SetWidths(new float[] { 70f, 44f });
            _pdfBankDetailTable.SetWidths(new float[] { 50f, 22f, 40f });


            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));

            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == data).FirstOrDefault();
            Site site = _ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();

            var paragraph3 = new Paragraph("\n\r\n\n\n");
            _document.Add(paragraph3);
            var paragraph = new Paragraph(site.FirstName+" "+ site.LastName, myFont);
            paragraph.Alignment = Element.ALIGN_LEFT;
            var paragraph1 = new Paragraph(site.AddressLine1+", "+site.AddressLine2+"\n"+site.City +" "+ site.State+"\n"+site.Country+site.Postcode
                , myFont1);
            paragraph.Alignment = Element.ALIGN_LEFT;
            paragraph1.Alignment = Element.ALIGN_LEFT;

            _document.Add(paragraph);
            _document.Add(paragraph1);

            string path = null;
            string filePath = "C:/inetpub/wwwroot/Mediflex_Template/Mediflex_Logo.png";
            path = filePath;
            string imgCombine = System.IO.Path.Combine(filePath);
            Image img = Image.GetInstance(imgCombine);
            img.SetAbsolutePosition(300, 730);
            _document.Add(img);


            #endregion

            this.ReportAction(data);
            this.ReportItems(data);
            this.InvoiceAmount(data);
            this.InvoiceAddress(data);
            _document.Close();
            return _memoryStream.ToArray();
        }

        public void ReportAction(string invoicenumber)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 18, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));

            var paragraph = new Paragraph("\n\n TAX INVOICE          \n", myFont1);
            paragraph.Alignment = Element.ALIGN_RIGHT;
            _document.Add(paragraph);
           

            PdfPCell cellTest3 = new PdfPCell(new Phrase(" ", myFont));
            PdfPCell cellTest1 = new PdfPCell(new Phrase("Date", myFont));
            PdfPCell cellTest2 = new PdfPCell(new Phrase("Invoice No", myFont));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest2.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
           
            cellTest3.BorderWidth = 0;
            cellTest1.BorderWidth = 0;
            cellTest2.BorderWidth = 0;
            _pdfTable.AddCell(cellTest3);
            _pdfTable.AddCell(cellTest1);
            _pdfTable.AddCell(cellTest2);

            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();
            
            if (invoice != null)
            {
                PdfPCell cellTest6 = new PdfPCell(new Phrase(" \n", myFont));
                cellTest6.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest6.MinimumHeight = 30f;
                cellTest6.BorderWidth = 0;
                _pdfTable.AddCell(cellTest6);

                PdfPCell cellTest7 = new PdfPCell(new Phrase(invoice.Invoicedate.ToString(), myFont));
                cellTest7.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest7.MinimumHeight = 30f;
                cellTest7.BorderWidth = 0;
                _pdfTable.AddCell(cellTest7);

                PdfPCell cellTest8 = new PdfPCell(new Phrase(invoice.Invoicenumber, myFont));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest8.MinimumHeight = 30f;
                cellTest8.BorderWidth = 0;
                _pdfTable.AddCell(cellTest8);
               
            }
            _document.Add(_pdfTable);


        }

        public void ReportItems(string invoicenumber)
        {
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));

          
            PdfPCell cellTest1 = new PdfPCell(new Phrase("Description", myFont1));
            PdfPCell cellTest2 = new PdfPCell(new Phrase("Quantity", myFont1));
            PdfPCell cellTest3 = new PdfPCell(new Phrase("Unit Price ", myFont1));
            PdfPCell cellTest0 = new PdfPCell(new Phrase("Amount ", myFont1));
            PdfPCell cellTest4 = new PdfPCell(new Phrase("GST Amt", myFont1));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest2.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest3.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest0.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest4.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest1.BorderWidth = 0;
            cellTest2.BorderWidth = 0;
            cellTest3.BorderWidth = 0;
            cellTest0.BorderWidth = 0;
            cellTest4.BorderWidth = 0;
            _pdfItemTable.AddCell(cellTest1);
            _pdfItemTable.AddCell(cellTest2);
            _pdfItemTable.AddCell(cellTest3);
            _pdfItemTable.AddCell(cellTest0);
            _pdfItemTable.AddCell(cellTest4);


            List<Invoiceitem> invoiceitems = _ctx.Invoiceitems.Where(x => x.Invoicenumber == invoicenumber).ToList();
            foreach (Invoiceitem invoiceitem in invoiceitems)
            {

                PdfPCell cellTest7 = new PdfPCell(new Phrase(invoiceitem.Itemdescription, myFont2));
                cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest7.MinimumHeight = 25f;
                cellTest7.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest7);
             

                PdfPCell cellTest851 = new PdfPCell(new Phrase(invoiceitem.Quantity.ToString(), myFont2));
                cellTest851.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest851.MinimumHeight = 25f;
                cellTest851.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest851);

                PdfPCell cellTest9 = new PdfPCell(new Phrase("$ "+ invoiceitem.Unitpriceextax, myFont2));
                cellTest9.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest9.MinimumHeight = 25f;
                cellTest9.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest9);

                PdfPCell cellTest100 = new PdfPCell(new Phrase("$ "+ invoiceitem.Linetotalextax, myFont2));
                cellTest100.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest100.MinimumHeight = 25f;
                cellTest100.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest100);

                PdfPCell cellTest101 = new PdfPCell(new Phrase("$ "+ (invoiceitem.Linetotalextax*10)/100,  myFont2));
                cellTest101.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest101.MinimumHeight = 25f;
                cellTest101.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest101);
             
            }

            _document.Add(_pdfItemTable);

        }

        public void InvoiceAmount(string invoicenumber)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 11, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();

            var paragraph = new Paragraph("\n\n", myFont1);
            paragraph.Alignment = Element.ALIGN_LEFT;
            _document.Add(paragraph);

            PdfPCell cellTest6 = new PdfPCell(new Phrase(" ", myFont2));
            cellTest6.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest6.BorderWidth = 0;
            cellTest6.MinimumHeight = 25f;
            _pdfSubtotalTable.AddCell(cellTest6);

            PdfPCell cellTest7 = new PdfPCell(new Phrase(" Subtotal (ex GST)", myFont1));
            cellTest7.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest7.MinimumHeight = 25f;
            cellTest7.BorderColor = BaseColor.Black;
            cellTest7.BorderWidth = 0;
            _pdfSubtotalTable.AddCell(cellTest7);
            if (invoice.Invoicetotalexgst!=null)
            {
                PdfPCell cellTest8 = new PdfPCell(new Phrase("$ " + invoice.Invoicetotalexgst, myFont1));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest8.MinimumHeight = 25f;
                cellTest8.BorderColor = BaseColor.Black;
                cellTest8.BorderWidth = 0;
                _pdfSubtotalTable.AddCell(cellTest8);
            }
            else
            {
                PdfPCell cellTest8 = new PdfPCell(new Phrase(" " , myFont1));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest8.MinimumHeight = 25f;
                cellTest8.BorderColor = BaseColor.Black;
                cellTest8.BorderWidth = 0;
                _pdfSubtotalTable.AddCell(cellTest8);
            }
            
            PdfPCell cellTest1 = new PdfPCell(new Phrase("Due Date: ", myFont2));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest1.BorderWidth = 0;
            cellTest1.MinimumHeight = 25f;
            _pdfPaymentTable.AddCell(cellTest1);
            if (invoice != null)
            {
                PdfPCell cellTest2 = new PdfPCell(new Phrase(invoice.Duedate.ToString(), myFont2));
                cellTest2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest2.MinimumHeight = 25f;
                cellTest2.BorderColor = BaseColor.Black;
                cellTest2.BorderWidth = 0;
                _pdfPaymentTable.AddCell(cellTest2);
            }
            else
            {
                PdfPCell cellTest2 = new PdfPCell(new Phrase(" ", myFont2));
                cellTest2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest2.MinimumHeight = 25f;
                cellTest2.BorderColor = BaseColor.Black;
                cellTest2.BorderWidth = 0;
                _pdfPaymentTable.AddCell(cellTest2);

            }

            PdfPCell cellTest5 = new PdfPCell(new Phrase("  ", myFont2));
            cellTest5.BorderWidth = 0;
            cellTest5.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            _pdfPaymentTable.AddCell(cellTest5);
            PdfPCell cellTest3 = new PdfPCell(new Phrase("    GST ", myFont1));
            cellTest3.BorderWidth = 0;
            cellTest3.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest3.MinimumHeight = 25f;
            _pdfPaymentTable.AddCell(cellTest3);

           
                PdfPCell cellTest4 = new PdfPCell(new Phrase("$ "+ invoice.Invoicegst, myFont1));
                cellTest4.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest4.BorderWidth = 0;
                cellTest4.MinimumHeight = 25f;
                _pdfPaymentTable.AddCell(cellTest4);
        
           
            PdfPCell cellTest9 = new PdfPCell(new Phrase("Thanks for your payment ", myFont2));
            cellTest9.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest9.BorderWidth = 0;
            cellTest9.MinimumHeight = 25f;
            _pdfTotalTable.AddCell(cellTest9);

            PdfPCell cellTest10 = new PdfPCell(new Phrase(" Total inc GST", myFont2));
            cellTest10.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest10.MinimumHeight = 25f;
            cellTest10.BorderColor = BaseColor.Black;
            cellTest10.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest10);

            PdfPCell cellTest11 = new PdfPCell(new Phrase("$ "+ invoice.Invoicetotalinclgst, myFont1));
            cellTest11.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest11.MinimumHeight = 25f;
            cellTest11.BorderColor = BaseColor.Black;
            cellTest11.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest11);

            PdfPCell cellTest12 = new PdfPCell(new Phrase(" ", myFont2));
            cellTest12.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest12.BorderWidth = 0;
            cellTest12.MinimumHeight = 25f;
            _pdfTotalTable.AddCell(cellTest12);

            PdfPCell cellTest13 = new PdfPCell(new Phrase(" Payments/Credits", myFont2));
            cellTest13.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest13.MinimumHeight = 25f;
            cellTest13.BorderColor = BaseColor.Black;
            cellTest13.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest13);

            PdfPCell cellTest14 = new PdfPCell(new Phrase("$ "+invoice.Paidamount, myFont1));
            cellTest14.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest14.MinimumHeight = 25f;
            cellTest14.BorderColor = BaseColor.Black;
            cellTest14.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest14);

            PdfPCell cellTest15 = new PdfPCell(new Phrase(" ", myFont2));
            cellTest15.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest15.BorderWidth = 0;
            cellTest15.MinimumHeight = 25f;
            _pdfTotalTable.AddCell(cellTest15);

            PdfPCell cellTest16 = new PdfPCell(new Phrase(" Balance Due", myFont2));
            cellTest16.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest16.MinimumHeight = 25f;
            cellTest16.BorderColor = BaseColor.Black;
            cellTest16.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest16);

            PdfPCell cellTest17 = new PdfPCell(new Phrase("$ "+(invoice.Invoicetotalinclgst-invoice.Paidamount), myFont1));
            cellTest17.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest17.MinimumHeight = 25f;
            cellTest17.BorderColor = BaseColor.Black;
            cellTest17.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest17);

            _document.Add(_pdfSubtotalTable);
            _document.Add(_pdfPaymentTable);
            _document.Add(_pdfTotalTable);
         
        }

        public void InvoiceAddress(string invoicenumber)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 8, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 11, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Calibri", 10, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();

            var paragraph = new Paragraph("\n\n", myFont1);
            paragraph.Alignment = Element.ALIGN_LEFT;
            _document.Add(paragraph);

            PdfPCell cellTest1 = new PdfPCell(new Phrase("Payment/Direct Deposit to: ", myFont2));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest1.BorderWidth = 0;
            cellTest1.MinimumHeight = 25f;
            _pdfAddressTable.AddCell(cellTest1);
            
                PdfPCell cellTest2 = new PdfPCell(new Phrase("", myFont2));
                cellTest2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest2.MinimumHeight = 25f;
                cellTest2.BorderColor = BaseColor.Black;
                cellTest2.BorderWidth = 0;
            _pdfAddressTable.AddCell(cellTest2);
          
            PdfPCell cellTest3 = new PdfPCell(new Phrase("From: ", myFont1));
            cellTest3.BorderWidth = 0;
            cellTest3.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest3.MinimumHeight = 25f;
            _pdfAddressTable.AddCell(cellTest3);


            PdfPCell cellTest4 = new PdfPCell(new Phrase("$ ", myFont1));
            cellTest4.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest4.BorderWidth = 0;
            cellTest4.MinimumHeight = 25f;
            _pdfAddressTable.AddCell(cellTest4);

            PdfPCell cellTest5 = new PdfPCell(new Phrase("Ozdocs International Pty Ltd\r\nUnit 4, 7 Packard Avenue Castle Hill NSW 2154 ", myFont2));
            cellTest5.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest5.BorderWidth = 0;
            cellTest5.MinimumHeight = 25f;
            _pdfCompAddressTable.AddCell(cellTest5);

            PdfPCell cellTest7 = new PdfPCell(new Phrase("From: ", myFont1));
            cellTest7.BorderWidth = 0;
            cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest7.MinimumHeight = 25f;
            _pdfCompAddressTable.AddCell(cellTest7);


            PdfPCell cellTest8 = new PdfPCell(new Phrase("Bank Details: ", myFont2));
            cellTest8.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest8.BorderWidth = 0;
            cellTest8.MinimumHeight = 25f;
            _pdfBankDetailTable.AddCell(cellTest8);
            PdfPCell cellTest9 = new PdfPCell(new Phrase("\nInvoice No. ", myFont2));
            cellTest9.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest9.BorderWidth = 0;
            cellTest9.MinimumHeight = 25f;
            _pdfBankDetailTable.AddCell(cellTest9);
            PdfPCell cellTest10 = new PdfPCell(new Phrase(" ", myFont1));
            cellTest10.BorderWidth = 0;
            cellTest10.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest10.MinimumHeight = 25f;
            _pdfBankDetailTable.AddCell(cellTest10);

            _document.Add(_pdfAddressTable);
            _document.Add(_pdfCompAddressTable);
            _document.Add(_pdfBankDetailTable);

        }

  }
}