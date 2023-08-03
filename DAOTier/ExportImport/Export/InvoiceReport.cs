
using System.IO;
using System.Numerics;
using System.Text;
using System.Xml.Linq;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using NetTopologySuite.Mathematics;
using NodaTime;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Document = iTextSharp.text.Document;
using Paragraph = iTextSharp.text.Paragraph;

namespace Edi.DataAccessLayer
{
    public class InvoiceReport : PdfPageEventHelper
    {
        private localdbContext _ctx;

        public InvoiceReport(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        #region Declaration
        public int _totalColumn = 5;
        public int _totalMinutesColumn = 2;
        public int _totalMeetingColumn = 2;

        public Document _document;
        public PdfPTable _pdfTable = new PdfPTable(3);
        public PdfPTable _pdfItemTable = new PdfPTable(6);
        public PdfPTable _pdfPaymentTable = new PdfPTable(5);
        public PdfPTable _pdfSubtotalTable = new PdfPTable(3);
        public PdfPTable _pdfTotalTable = new PdfPTable(3);
        public PdfPTable _pdfCompAddressTable = new PdfPTable(2);
        public PdfPTable _pdfBankDetailTable = new PdfPTable(4);
        PdfPTable footerTbl = new PdfPTable(1);
        PdfPTable taxInvoiceTable = new PdfPTable(1);
        PdfPTable headerAddressTable = new PdfPTable(1);

        public PdfPCell _pdfPCell;
        public PdfPCell _pdfMinutesPCell;
        public PdfPCell _pdfMeetingPCell;

        public MemoryStream _memoryStream = new MemoryStream();

        #endregion
        public byte[] ExecuteInvoicePdf(string data)
        {
            #region
            _document = new Document(iTextSharp.text.PageSize.A4, 20f, 20f, 20f, 20f);
            _document.SetPageSize(iTextSharp.text.PageSize.A4);
            PdfPCell _pdfMinutesPCell = new PdfPCell(new Phrase("red cell"));
            _pdfMinutesPCell.BackgroundColor = BaseColor.Red;
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);

            _document.Open();
            _pdfTable.WidthPercentage = 100;
            _pdfItemTable.WidthPercentage = 100;
            _pdfPaymentTable.WidthPercentage = 100;
            _pdfSubtotalTable.WidthPercentage = 100;
            _pdfTotalTable.WidthPercentage = 100;
         
            _pdfCompAddressTable.WidthPercentage = 100;
            _pdfBankDetailTable.WidthPercentage = 100;
            _pdfCompAddressTable.TotalWidth = 556;
            _pdfBankDetailTable.TotalWidth = 556;
            _pdfSubtotalTable.TotalWidth = 550;
            _pdfPaymentTable.TotalWidth = 550;
            _pdfTotalTable.TotalWidth = 550;
            _pdfItemTable.TotalWidth = 560;
            taxInvoiceTable.TotalWidth = 511;
            _pdfTable.TotalWidth = 560;
            headerAddressTable.TotalWidth = 560; 

            _pdfTable.SetWidths(new float[] {50f, 8f, 17f });
            _pdfItemTable.SetWidths(new float[] {1f,55f, 9f, 9f, 9f, 11f });
            _pdfPaymentTable.SetWidths(new float[] { 15f, 80f, 1f, 22f, 22f });
            _pdfSubtotalTable.SetWidths(new float[] {67f, 31.5f, 22f });
            _pdfTotalTable.SetWidths(new float[] { 67f, 31.5f, 22f });
            _pdfCompAddressTable.SetWidths(new float[] { 70f, 44f });
            _pdfBankDetailTable.SetWidths(new float[] { 67f, 18f, 22f,2f });
            taxInvoiceTable.SetWidths(new float[] { 100 });
            headerAddressTable.SetWidths(new float[] { 100 });

            iTextSharp.text.Font myFont = FontFactory.GetFont("Calibri", 10, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Calibri", 10, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Calibri", 8, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));

           try
            {
                string path = null;
                string filePath = "C:/inetpub/wwwroot/Mediflex_Template/Mediflex_Logo.png";
                path = filePath;
                string imgCombine = System.IO.Path.Combine(filePath);
                Image img = Image.GetInstance(imgCombine);
                img.SetAbsolutePosition(325, 740);
                _document.Add(img);

                // Draw the border
                PdfContentByte content = writer.DirectContent;
                content.SetLineWidth(1f);
                content.SetRgbColorStroke(0, 0, 0); // Black color
                content.Rectangle(20f, 285f, PageSize.A4.Width - 40f, PageSize.A4.Height - 586.8f); // First Rectangle
                content.Rectangle(20f, 170f, PageSize.A4.Width - 40f, PageSize.A4.Height - 735.8f); //Second border
                content.Rectangle(20f, 40f, PageSize.A4.Width - 40f, PageSize.A4.Height - 720.8f);//Bottom border
                content.Stroke();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An Exception has occurred : {0}", ex.Message);
            }
            writer.PageEvent = new Footer();
            #endregion
            this.HeaderAddress(data, writer);
            this.ReportAction(data, writer);
            this.ReportItems(data, writer);
            this.InvoiceAmount(data, writer);
            this.InvoiceAddress(data, writer);
            _document.Close();
            return _memoryStream.ToArray();
        }
        public void HeaderAddress(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 8.5f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();
            Site site = _ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();
            PdfPCell cellTest6 = new PdfPCell(new Phrase(site.Company, myFont));
            cellTest6.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest6.BorderWidth = 0;
            cellTest6.FixedHeight = 13;
            headerAddressTable.AddCell(cellTest6);
            PdfPCell cellTest7 = new PdfPCell(new Phrase( site.AddressLine1 + ", " + site.AddressLine2 , myFont));
            cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest7.BorderWidth = 0;
            cellTest7.FixedHeight = 13;
            headerAddressTable.AddCell(cellTest7);
            PdfPCell cellTest8 = new PdfPCell(new Phrase( site.City + " " + site.State , myFont));
            cellTest8.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest8.BorderWidth = 0;
            cellTest8.FixedHeight = 13;
            headerAddressTable.AddCell(cellTest8);
            PdfPCell cellTest9 = new PdfPCell(new Phrase(site.Country + site.Postcode, myFont));
            cellTest9.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest9.BorderWidth = 0;
            cellTest9.FixedHeight = 13;
            headerAddressTable.AddCell(cellTest9);
            headerAddressTable.WriteSelectedRows(0, -1, 19, 723.5f, writer.DirectContent);
        }
        public void ReportAction(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 9.4f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial-Bold", 16.1f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial", 12f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));

            PdfPCell cell = new PdfPCell();
            cell.AddElement(_pdfTable);
            cell.BorderWidthBottom = 10f;
            cell.BorderWidthLeft = 1f;
            cell.BorderWidthTop = 1f;
            cell.BorderWidthRight = 1f;

            PdfPCell taxcell = new PdfPCell(new Phrase(" TAX INVOICE          ", myFont1));
            taxcell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            taxcell.MinimumHeight = 30f;
            taxcell.BorderWidth = 0;
            taxInvoiceTable.AddCell(taxcell);
            taxInvoiceTable.WriteSelectedRows(0, -1, 19, 610.5f, writer.DirectContent); 
            PdfPCell cellTest3 = new PdfPCell(new Phrase(" ", myFont));
            PdfPCell cellTest1 = new PdfPCell(new Phrase("\nDate", myFont));
            PdfPCell cellTest2 = new PdfPCell(new Phrase("\nInvoice No", myFont));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest2.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
           
            cellTest3.BorderWidth = 0;
            cellTest1.BorderWidth = 0;
            cellTest2.BorderWidth = 0;
            cellTest3.MinimumHeight= 15;
            cellTest1.MinimumHeight = 15;
            cellTest2.MinimumHeight = 15;
            _pdfTable.AddCell(cellTest3);
            _pdfTable.AddCell(cellTest1);
            _pdfTable.AddCell(cellTest2);
            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();
            
            if (invoice != null)
            {
                PdfPCell cellTest6 = new PdfPCell(new Phrase(" ", myFont));
                cellTest6.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest6.MinimumHeight = 30f;
                cellTest6.BorderWidth = 0;
                _pdfTable.AddCell(cellTest6);

                PdfPCell cellTest7 = new PdfPCell(new Phrase(invoice.Invoicedate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), myFont));
                cellTest7.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                //cellTest7.MinimumHeight = 30f;
                cellTest7.PaddingTop= 6;
                cellTest7.BorderWidth = 0;
                _pdfTable.AddCell(cellTest7);
                PdfPCell cellTest8 = new PdfPCell(new Phrase(invoice.Invoicenumber, myFont));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                //cellTest8.MinimumHeight = 30f;
                cellTest8.BorderWidth = 0;
                cellTest8.PaddingTop = 6;
                _pdfTable.AddCell(cellTest8);
            }
            _pdfTable.WriteSelectedRows(0, -1, 19, 590.5f, writer.DirectContent);
        }

        public void ReportItems(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 9.6f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial", 8.5f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));

            PdfPCell cell1 = new PdfPCell(new Phrase(" ", myFont1));
            PdfPCell cellTest1 = new PdfPCell(new Phrase("                                   Description", myFont1));
            PdfPCell cellTest2 = new PdfPCell(new Phrase("Quantity", myFont1));
            PdfPCell cellTest3 = new PdfPCell(new Phrase("Unit Price ", myFont1));
            PdfPCell cellTest0 = new PdfPCell(new Phrase("Amount ", myFont1));
            PdfPCell cellTest4 = new PdfPCell(new Phrase("GST Amt", myFont1));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest2.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest3.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest0.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest4.HorizontalAlignment = PdfPCell.ALIGN_CENTER;

            cellTest1.PaddingTop = 10;
            cellTest2.PaddingTop = 10;
            cellTest3.PaddingTop = 10;
            cellTest0.PaddingTop = 10;
            cellTest4.PaddingTop = 10;

            cellTest1.BorderWidth = 0;
            cellTest2.BorderWidth = 0;
            cellTest3.BorderWidth = 0;
            cellTest0.BorderWidth = 0;
            cellTest4.BorderWidth = 0;
            cell1.BorderWidth = 0;
            _pdfItemTable.AddCell(cell1);
            _pdfItemTable.AddCell(cellTest1);
            _pdfItemTable.AddCell(cellTest2);
            _pdfItemTable.AddCell(cellTest3);
            _pdfItemTable.AddCell(cellTest0);
            _pdfItemTable.AddCell(cellTest4);
            List<Invoiceitem> invoiceitems = _ctx.Invoiceitems.Where(x => x.Invoicenumber == invoicenumber).ToList();
            foreach (Invoiceitem invoiceitem in invoiceitems)
            {
                PdfPCell cellBlank = new PdfPCell(new Phrase(" ", myFont2));
                cellBlank.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellBlank.MinimumHeight = 15f;
                cellBlank.BorderWidth = 0;
                _pdfItemTable.AddCell(cellBlank);

                PdfPCell cellTest7 = new PdfPCell(new Phrase(""+invoiceitem.Itemdescription, myFont2));
                cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest7.MinimumHeight = 15f;
                cellTest7.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest7);
                PdfPCell cellTest851 = new PdfPCell(new Phrase(invoiceitem.Quantity.ToString(), myFont2));
                cellTest851.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest851.MinimumHeight = 15f;
                cellTest851.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest851);
                PdfPCell cellTest9 = new PdfPCell(new Phrase("$"+ invoiceitem.Unitpriceextax, myFont2));
                cellTest9.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest9.MinimumHeight = 15f;
                cellTest9.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest9);
                PdfPCell cellTest100 = new PdfPCell(new Phrase("$"+ invoiceitem.Linetotalextax, myFont2));
                cellTest100.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest100.MinimumHeight = 15f;
                cellTest100.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest100);
                PdfPCell cellTest101 = new PdfPCell(new Phrase("$"+ (invoiceitem.Linetotalextax*10)/100,  myFont2));
                cellTest101.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest101.MinimumHeight = 15f;
                cellTest101.BorderWidth = 0;
                _pdfItemTable.AddCell(cellTest101);
            }
            _pdfItemTable.WriteSelectedRows(0, -1, 19, 545.5f, writer.DirectContent);
        }

        public void InvoiceAmount(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 9.2f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial", 9.2f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();

            PdfPCell cellTest6 = new PdfPCell(new Phrase(" ", myFont2));
            cellTest6.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest6.BorderWidth = 0;
            cellTest6.MinimumHeight = 20f;
            _pdfSubtotalTable.AddCell(cellTest6);

            PdfPCell cellTest7 = new PdfPCell(new Phrase(" Subtotal (ex GST)", myFont1));
            cellTest7.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest7.MinimumHeight = 20f;
            cellTest7.BorderColor = BaseColor.Black;
            cellTest7.BorderWidth = 0;
            _pdfSubtotalTable.AddCell(cellTest7);
            if (invoice.Invoicetotalexgst!=null)
            {
                PdfPCell cellTest8 = new PdfPCell(new Phrase("$" + invoice.Invoicetotalexgst+" ", myFont1));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest8.MinimumHeight = 20f;
                cellTest8.BorderColor = BaseColor.Black;
                cellTest8.BorderWidth = 0;
                _pdfSubtotalTable.AddCell(cellTest8);
            }
            else
            {
                PdfPCell cellTest8 = new PdfPCell(new Phrase(" " , myFont1));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest8.MinimumHeight = 20f;
                cellTest8.BorderColor = BaseColor.Black;
                cellTest8.BorderWidth = 0;
                _pdfSubtotalTable.AddCell(cellTest8);
            }
            
            PdfPCell cellTest1 = new PdfPCell(new Phrase("  Due Date: ", myFont2));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest1.BorderWidth = 0;
            cellTest1.MinimumHeight = 20f;
            _pdfPaymentTable.AddCell(cellTest1);
            if (invoice != null)
            {
                PdfPCell cellTest2 = new PdfPCell(new Phrase(invoice.Duedate.ToString("    dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), myFont2));
                cellTest2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest2.MinimumHeight = 20f;
                cellTest2.BorderColor = BaseColor.Black;
                cellTest2.BorderWidth = 0;
                _pdfPaymentTable.AddCell(cellTest2);
            }
            else
            {
                PdfPCell cellTest2 = new PdfPCell(new Phrase(" ", myFont2));
                cellTest2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest2.MinimumHeight = 20f;
                cellTest2.BorderColor = BaseColor.Black;
                cellTest2.BorderWidth = 0;
                _pdfPaymentTable.AddCell(cellTest2);
            }
            PdfPCell cellTest5 = new PdfPCell(new Phrase("  ", myFont2));
            cellTest5.BorderWidth = 0;
            cellTest5.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            _pdfPaymentTable.AddCell(cellTest5);

            PdfPCell cellTest3 = new PdfPCell(new Phrase("              GST ", myFont1));
            cellTest3.BorderWidth = 0;
            cellTest3.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest3.MinimumHeight = 20f;
            _pdfPaymentTable.AddCell(cellTest3);

            PdfPCell cellTest4 = new PdfPCell(new Phrase("$"+ invoice.Invoicegst + "  ", myFont1));
            cellTest4.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest4.BorderWidth = 0;
            cellTest4.MinimumHeight = 20f;
            _pdfPaymentTable.AddCell(cellTest4);

            PdfPCell cellTest9 = new PdfPCell(new Phrase("  Thanks for your payment ", myFont2));
            cellTest9.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest9.BorderWidth = 0;
            cellTest9.MinimumHeight = 20f;
            _pdfTotalTable.AddCell(cellTest9);

            PdfPCell cellTest10 = new PdfPCell(new Phrase(" Total inc GST", myFont2));
            cellTest10.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest10.MinimumHeight = 20f;
            cellTest10.BorderColor = BaseColor.Black;
            cellTest10.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest10);

            PdfPCell cellTest11 = new PdfPCell(new Phrase("$"+ invoice.Invoicetotalinclgst +"  ", myFont2));
            cellTest11.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest11.MinimumHeight = 20f;
            cellTest11.BorderColor = BaseColor.Black;
            cellTest11.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest11);

            PdfPCell cellTest12 = new PdfPCell(new Phrase(" ", myFont2));
            cellTest12.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest12.BorderWidth = 0;
            cellTest12.MinimumHeight = 20f;
            _pdfTotalTable.AddCell(cellTest12);

            PdfPCell cellTest13 = new PdfPCell(new Phrase(" Payments/Credits", myFont2));
            cellTest13.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest13.MinimumHeight = 20f;
            cellTest13.BorderColor = BaseColor.Black;
            cellTest13.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest13);

            PdfPCell cellTest14 = new PdfPCell(new Phrase("$"+invoice.Paidamount+"  ", myFont1));
            cellTest14.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest14.MinimumHeight = 20f;
            cellTest14.BorderColor = BaseColor.Black;
            cellTest14.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest14);

            PdfPCell cellTest15 = new PdfPCell(new Phrase(" ", myFont2));
            cellTest15.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest15.BorderWidth = 0;
            cellTest15.MinimumHeight = 20f;
            _pdfTotalTable.AddCell(cellTest15);

            PdfPCell cellTest16 = new PdfPCell(new Phrase(" Balance Due", myFont2));
            cellTest16.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest16.MinimumHeight = 20f;
            cellTest16.BorderColor = BaseColor.Black;
            cellTest16.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest16);

            PdfPCell cellTest17 = new PdfPCell(new Phrase("$ "+(invoice.Invoicetotalinclgst-invoice.Paidamount), myFont2));
            cellTest17.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest17.MinimumHeight = 20f;
            cellTest17.BorderColor = BaseColor.Black;
            cellTest17.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest17);

            _pdfSubtotalTable.WriteSelectedRows(0, -1, 19, 272.5f, writer.DirectContent);
            _pdfPaymentTable.WriteSelectedRows(0, -1, 19, 250.5f, writer.DirectContent);
            _pdfTotalTable.WriteSelectedRows(0, -1, 19, 230.5f, writer.DirectContent);
        }
        public void InvoiceAddress(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 10.5f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial",8.5f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial",8.7f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont3 = FontFactory.GetFont("Arial", 9.8f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Rectangle rectangle = new Rectangle(10, 10, 100, 15);

            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();
            Site site = _ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();
            var paragraph1 = new Paragraph("\n", myFont1);
            paragraph1.Alignment = Element.ALIGN_LEFT;
            _document.Add(paragraph1);

            PdfPCell cellTest5 = new PdfPCell(new Phrase("  Payment/Direct Deposit to:\n\n  Ozdocs International Pty Ltd\r\n  Unit 4, 7 Packard Avenue Castle Hill NSW 2154 ", myFont2));
            cellTest5.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest5.BorderWidth = 0;
            cellTest5.PaddingTop = 6;
            cellTest5.MinimumHeight = 25f;
            _pdfCompAddressTable.AddCell(cellTest5);

            PdfPCell cellTest7 = new PdfPCell(new Phrase("From:\n\n" + site.AddressLine1 + ", " + site.AddressLine2 + "\n" + site.City + ", " + site.State + "\n" + site.Country+", " + site.Postcode, myFont1));
            cellTest7.BorderWidth = 0;
            cellTest7.PaddingTop = 6;
            cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest7.MinimumHeight = 25f;
            _pdfCompAddressTable.AddCell(cellTest7);
            _pdfCompAddressTable.WriteSelectedRows(0, -1, 19, 160.5f, writer.DirectContent);


            PdfPCell cellTest8 = new PdfPCell(new Phrase("  Bank Details:\n  National Australia Bank, BSB 082-167, Account No 55 844 0806", myFont2));
            cellTest8.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest8.BorderWidth = 0;
            cellTest8.MinimumHeight = 30f;
            _pdfBankDetailTable.AddCell(cellTest8);           

            PdfPCell cellTest9 = new PdfPCell(new Phrase("\nInvoice No. "+"\n", myFont3));
            cellTest9.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest9.BorderWidth = 0;
            cellTest9.MinimumHeight = 30f;
            _pdfBankDetailTable.AddCell(cellTest9);

            PdfPCell cellTest10 = new PdfPCell(new Phrase("\n"+ invoice.Invoicenumber+"\n", myFont3));
            cellTest10.BorderWidth = 0;
            cellTest10.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest10.MinimumHeight = 30f;
            _pdfBankDetailTable.AddCell(cellTest10);

            PdfPCell cellTest19 = new PdfPCell(new Phrase(" ", myFont1));
            cellTest19.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest19.MinimumHeight = 30f;
            cellTest19.BorderWidth = 0;
            _pdfBankDetailTable.AddCell(cellTest19);

            PdfPCell cellTest11 = new PdfPCell(new Phrase("\n  Remittance to: accounts@ozdocs.com.au ", myFont2));
            cellTest11.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest11.BorderWidth = 0;
            cellTest11.MinimumHeight = 10f;
            _pdfBankDetailTable.AddCell(cellTest11);

            PdfPCell cellTest12 = new PdfPCell(new Phrase("Amount Paid ", myFont));
            cellTest12.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest12.BorderWidth = 0;
            cellTest12.MinimumHeight = 10f;
            _pdfBankDetailTable.AddCell(cellTest12);

            PdfPCell cellTest13 = new PdfPCell(new Phrase("$ "+invoice.Paidamount, myFont1));
            cellTest13.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest13.MinimumHeight = 10f;
            _pdfBankDetailTable.AddCell(cellTest13);

            PdfPCell cellTest17 = new PdfPCell(new Phrase(" ", myFont1));
            cellTest17.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest17.MinimumHeight = 10f;
            cellTest17.BorderWidth = 0;
            _pdfBankDetailTable.AddCell(cellTest17);

            //PdfPCell cellTest14 = new PdfPCell(new Phrase(" ", myFont2));
            //cellTest14.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            //cellTest14.BorderWidth = 0;
            //cellTest14.MinimumHeight = 5f;
            //_pdfBankDetailTable.AddCell(cellTest14);

            //PdfPCell cellTest15 = new PdfPCell(new Phrase(" ", myFont));
            //cellTest15.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            //cellTest15.BorderWidth = 0;
            //cellTest15.MinimumHeight = 5f;
            //_pdfBankDetailTable.AddCell(cellTest15);

            //PdfPCell cellTest16 = new PdfPCell(new Phrase(" ", myFont1));
            //cellTest16.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            //cellTest16.BorderWidth = 0;
            //cellTest16.MinimumHeight = 5f;
            //_pdfBankDetailTable.AddCell(cellTest16);

            //PdfPCell cellTest18 = new PdfPCell(new Phrase(" ", myFont1));
            //cellTest18.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            //cellTest18.BorderWidth = 0;
            //cellTest18.MinimumHeight = 5f;
            //_pdfBankDetailTable.AddCell(cellTest18);
            _pdfBankDetailTable.WriteSelectedRows(0, -1, 19, 110.5f, writer.DirectContent);
        }

    }
    public partial class Footer : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document doc)
        {

            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 8.5f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));

            Paragraph footer = new Paragraph("\nOZDOCS INTERNATIONAL PTY LTD       ABN 89 095 021 622        Unit 4, 7 Packard Avenue, Castle Hill NSW 2154        Phone (02) 9899 2000", myFont1);
            footer.Alignment = Element.ALIGN_RIGHT;
            PdfPTable footerTbl = new PdfPTable(1);
            footerTbl.TotalWidth = 550;
            footerTbl.HorizontalAlignment = Element.ALIGN_LEFT;
            PdfPCell cell = new PdfPCell(footer);
            cell.Border = 0;
            cell.PaddingBottom= 5;
            footerTbl.AddCell(cell);
            PdfPCell cell1 = new PdfPCell(new Phrase(" "));
            cell1.Border = 1;
            cell1.BorderWidthTop= 2;
            footerTbl.AddCell(cell1);
            footerTbl.WriteSelectedRows(0, -1,19, 38, writer.DirectContent);
        }
    }
}