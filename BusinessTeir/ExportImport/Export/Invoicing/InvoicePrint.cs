using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using static NPOI.HSSF.Util.HSSFColor;

namespace BusinessTeir.ExportImport.Export.Invoicing
{
    public class InvoicePrint : PdfPageEventHelper
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;
        public InvoicePrint(BusinessContext btx, localdbContext ctx, SignedInUserPrivilege signedInUserPrivilege)
        {
            this._btx = btx;
            this._ctx = ctx;
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        #region Declaration
        public Document _document;
        public PdfPTable _pdfTableDetails = new PdfPTable(2);
        public PdfPTable _PdfTableBody = new PdfPTable(1);
        public PdfPTable _headerTable = new PdfPTable(1);
        public PdfPTable _headerTable1 = new PdfPTable(2);
        public PdfPTable _headerTable2 = new PdfPTable(1);
        public PdfPTable _headerTable3 = new PdfPTable(2);
        /*  public PdfPTable _headerTable4 = new PdfPTable(1);*/
        public PdfPCell _pdfPCell;

        public MemoryStream _memoryStream = new MemoryStream();
        #endregion
        public byte[] PrintInvoice(List<Invoice> invoice)
        {
            #region
            _document = new Document(PageSize.A4, 0f, 0f, 30f, 30f);
            _document.SetPageSize(PageSize.A4);
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);
            _document.Open();

            writer.PageEvent = new InvoiceFooter();

            _pdfTableDetails.WidthPercentage = 100;
            _PdfTableBody.WidthPercentage = 100;
            _headerTable.WidthPercentage = 50;

            _pdfTableDetails.SetWidths(new float[] { 7f, 93f });
            _PdfTableBody.SetWidths(new float[] { 100f });
            _headerTable.SetWidths(new float[] { 100 });
            _headerTable.SetWidths(new float[] { 100 });
            _headerTable1.SetWidths(new float[] { 70, 30 });
            _headerTable2.SetWidths(new float[] { 100 });
            _headerTable3.SetWidths(new float[] { 70, 30 });
            /*  _headerTable4.SetWidths(new float[] { 100 });*/

            #endregion
            foreach (Invoice invoice1 in invoice)
            {

                this.headerDetails(invoice1, writer);
            }
            _document.Close();
            return _memoryStream.ToArray();
        }
        public static string GetOrdinalSuffix(int day)
        {
            if (day % 10 == 1 && day != 11) return "st";
            if (day % 10 == 2 && day != 12) return "nd";
            if (day % 10 == 3 && day != 13) return "rd";
            return "th";
        }

        public static string FormatDateWithOrdinal(DateTime date)
        {
            int day = date.Day;
            string month = date.ToString("MMMM");
            string year = date.ToString("yyyy");
            string ordinalSuffix = GetOrdinalSuffix(day);
            return $"{day}{ordinalSuffix} {month}, {year}";
        }
        private void headerDetails(Invoice invoice, PdfWriter writer)
        {
           
            Font font1 = FontFactory.GetFont("verdena", 20, Font.BOLD, new BaseColor(31, 73, 125));
            Font font2 = FontFactory.GetFont("verdena", 12, Font.NORMAL, new BaseColor(0, 0, 0));
            Font font3 = FontFactory.GetFont("verdena", 9, Font.NORMAL, new BaseColor(0, 0, 0));
            Font font4 = FontFactory.GetFont("verdena", 10, Font.NORMAL, new BaseColor(0, 0, 0));
            Font font5 = FontFactory.GetFont("verdena", 12, Font.BOLD, new BaseColor(0, 0, 0));

            Font font6 = FontFactory.GetFont("verdena", 11, Font.NORMAL, new BaseColor(0, 0, 0));
            font6.SetStyle(Font.UNDERLINE);
            Font font7 = FontFactory.GetFont("verdena", 9, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font8 = FontFactory.GetFont("verdena", 11, Font.BOLD, new BaseColor(0, 0, 0));
            Font font9 = FontFactory.GetFont("verdena", 14, Font.BOLD, new BaseColor(152, 203, 0));
            Font font10 = FontFactory.GetFont("verdena", 12, Font.BOLD, new BaseColor(0, 0, 0));
            font10.SetStyle(Font.UNDERLINE);
            Font urlFont = FontFactory.GetFont("verdena", 10, Font.UNDERLINE, new BaseColor(31, 73, 125));
            Font font11 = FontFactory.GetFont("verdena", 10, Font.NORMAL, new BaseColor(31, 73, 125));

            //string path1 = null;
            //string filePath1 = "C:/inetpub/wwwroot/Angular_Projects_Templates/Talman_Crm_Template/talman-logo.png";
            //path1 = filePath1;
            //string imgCombine1 = System.IO.Path.Combine(filePath1);
            //iTextSharp.text.Image img1 = iTextSharp.text.Image.GetInstance(imgCombine1);
            //img1.SetAbsolutePosition(320, 765);
            //_document.Add(img1);

            DocumentPrintTemplate documentPrintTemplate = this._btx.GetDocumentPrintTemplatesManager().GetDocumentPrintTemplatesRepository().getDetails("InvoiceTalmanLogo");
            Image companyLogo = Image.GetInstance(documentPrintTemplate.TemplateFileBody);


            SpClient spClient = this._btx.GetClientManager().GetClientRepository().GetByCuRecno(invoice.CuRecNo);           
            //SpContact spContact = this._btx.GetSpContactsManager().GetContactRepository().Get(invoice.CuRecNo);



            PdfContentByte cb = writer.DirectContent;

            if (companyLogo != null)
            {
                // Set the absolute position of the image
                companyLogo.SetAbsolutePosition(320, 765);

                // Add the image to the PdfContentByte with its actual size
                cb.AddImage(companyLogo);
            }



            if (invoice.InvoiceTotalInclGst < 0)
            {
                PdfPCell cellHeader1 = new PdfPCell(new Phrase("CREDIT NOTE", font1));
                cellHeader1.Border = 0;
                cellHeader1.PaddingTop = 90;
                cellHeader1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                _headerTable.AddCell(cellHeader1);
                _document.Add(_headerTable);
            }
            else
            {
                PdfPCell cellHeader1 = new PdfPCell(new Phrase("TAX INVOICE", font1));
                cellHeader1.Border = 0;
                cellHeader1.PaddingTop = 90;
                cellHeader1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                _headerTable.AddCell(cellHeader1);
                _document.Add(_headerTable);
            }


            PdfPCell cellHeader2 = new PdfPCell(new Phrase("Sunil Kumar Singh", font2));
            cellHeader2.Border = 0;
            //cellHeader2.PaddingTop = 20;
            //cellHeader2.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable1.AddCell(cellHeader2);

            PdfPCell cellHeader3 = new PdfPCell(new Phrase("", font2));
            cellHeader3.Border = 0;
            //cellHeader3.PaddingTop = 20;
            cellHeader3.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable1.AddCell(cellHeader3);

            PdfPCell cellHeader4 = new PdfPCell(new Phrase("FL -  FOX & LILLIE AUSTRALIA PTY LTD ", font2));
            cellHeader4.Border = 0;
            //cellHeader4.PaddingTop = 5;
            //cellHeader4.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable1.AddCell(cellHeader4);

            PdfPCell cellHeader5 = new PdfPCell(new Phrase("Invoice No:", font2));
            cellHeader5.Border = 0;
            //cellHeader5.PaddingBottom = 20;
            cellHeader5.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable1.AddCell(cellHeader5);

            Phrase phrase = new Phrase();
            phrase.Add(new Chunk(invoice.BillBuildingName + " " ?? " ", font2));
            //phrase.Add(new Chunk(invoice.BillState + "  ", font2));
            phrase.Add(new Chunk(invoice.BillStreetName ?? " ", font2));


            PdfPCell cellHeader6 = new PdfPCell(phrase);
            cellHeader6.Border = 0;
            //cellHeader6.PaddingBottom = 20;
            //cellHeader6.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable1.AddCell(cellHeader6);

            PdfPCell cellHeader7 = new PdfPCell(new Phrase(invoice.InvoiceNumber ?? " ", font2));
            cellHeader7.Border = 0;
            //cellHeader7.PaddingTop = 20;
            cellHeader7.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable1.AddCell(cellHeader7);


            PdfPCell cellHeader8 = new PdfPCell(new Phrase("", font2));
            cellHeader8.Border = 0;
            cellHeader8.PaddingTop = -14;
            //cellHeader8.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable1.AddCell(cellHeader8);


            PdfPCell cellHeader9 = new PdfPCell(new Phrase("Due Date:", font2));
            cellHeader9.Border = 0;
            //cellHeader9.PaddingTop = 20;
            cellHeader9.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable1.AddCell(cellHeader9);


            Phrase phrase1 = new Phrase();
            phrase1.Add(new Chunk(invoice.BillCountry + "  " ?? " ", font2));
            phrase1.Add(new Chunk(invoice.BillState + "  " ?? " ", font2));
            phrase1.Add(new Chunk(invoice.BillPostcode ?? " ", font2));    

            // Create the cell with the formatted phrase
            PdfPCell cellHeader10 = new PdfPCell(phrase1);
            cellHeader10.Border = 0;
            //cellHeader10.PaddingTop = -14;
            //cellHeader10.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable1.AddCell(cellHeader10);

            //PdfPCell cellHeader10 = new PdfPCell(new Phrase("" +(invoice.BillCountry) + (invoice.BillState) + (invoice.BillPostcode), font2));
            //cellHeader10.Border = 0;
            ////cellHeader10.PaddingTop = -14;
            ////cellHeader10.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            //_headerTable1.AddCell(cellHeader10);

            PdfPCell cellHeader11 = new PdfPCell(new Phrase((invoice.DueDate).ToString("dd/MM/yyyy") ?? " ", font2));
            cellHeader11.Border = 0;
            //cellHeader11.PaddingTop = 20;
            cellHeader11.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable1.AddCell(cellHeader11);




            PdfPCell cellHeader12 = new PdfPCell(new Phrase("", font2));
            cellHeader12.Border = 0;
            //cellHeader12.PaddingTop = -14;
            //cellHeader8.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable1.AddCell(cellHeader12);

            PdfPCell cellHeader13 = new PdfPCell(new Phrase("Amount", font5));
            cellHeader13.Border = 0;
            //cellHeader13.PaddingTop = 20;
            cellHeader13.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable1.AddCell(cellHeader13);


            PdfPCell cellHeader14 = new PdfPCell(new Phrase("", font2));
            cellHeader14.Border = 0;
            //cellHeader14.PaddingTop = -14;
            //cellHeader14.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable1.AddCell(cellHeader14);

            PdfPCell cellHeader15 = new PdfPCell(new Phrase("$" + (invoice.InvoiceTotalInclGst) ?? " ", font2));
            cellHeader15.Border = 0;
            //cellHeader15.PaddingTop = 20;
            cellHeader15.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable1.AddCell(cellHeader15);


            PdfPCell cellHeader16 = new PdfPCell(new Phrase("Date " + (invoice.InvoiceDate).ToString("dd/MM/yyyy") ?? " ", font2));
            cellHeader16.Border = 0;
            //cellHeader16.PaddingTop = -14;
            //cellHeader16.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable1.AddCell(cellHeader16);

            PdfPCell cellHeader17 = new PdfPCell(new Phrase("", font2));
            cellHeader17.Border = 0;
            //cellHeader17.PaddingTop = 20;
            cellHeader17.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable1.AddCell(cellHeader17);

            _document.Add(_headerTable1);



            if (invoice.InvoiceTotalInclGst < 0)
            {

                PdfPCell cellHeader18 = new PdfPCell(new Phrase("Credit Note ", font9));
                cellHeader18.Border = 0;
                cellHeader18.PaddingTop = 50;
                cellHeader18.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                _headerTable2.AddCell(cellHeader18);
                _document.Add(_headerTable2);
            }
            else
            {
                PdfPCell cellHeader18 = new PdfPCell(new Phrase("APPLICATION SERVICE PROVIDER FEES", font9));
                cellHeader18.Border = 0;
                cellHeader18.PaddingTop = 50;
                cellHeader18.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                _headerTable2.AddCell(cellHeader18);
                _document.Add(_headerTable2);
            }

            PdfPCell cellHeader19 = new PdfPCell(new Phrase("Removal of 2 x users: FOXMGS,, FOXMPRUE ", font3));
            cellHeader19.Border = 0;
            cellHeader19.PaddingTop = 30;
            //cellHeader19.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable3.AddCell(cellHeader19);

            PdfPCell cellHeader20 = new PdfPCell(new Phrase("$" + (invoice.InvoiceTotalExGst), font2));
            cellHeader20.Border = 0;
            //cellHeader20.PaddingTop = 20;
            cellHeader20.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable3.AddCell(cellHeader20);

            PdfPCell cellHeader21 = new PdfPCell(new Phrase("Pro rata August - 31 December 2024 (5 months) ", font3));
            cellHeader21.Border = 0;
            //cellHeader21.PaddingTop = -16;
            //cellHeader21.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable3.AddCell(cellHeader21);

            PdfPCell cellHeader22 = new PdfPCell(new Phrase("", font4));
            cellHeader22.Border = 0;
            //cellHeader22.PaddingTop = 20;
            cellHeader22.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable3.AddCell(cellHeader22);



            PdfPCell cellHeader23 = new PdfPCell(new Phrase("GST:", font4));
            cellHeader23.Border = 0;
            cellHeader23.PaddingTop = 120;
            //cellHeader23.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable3.AddCell(cellHeader23);

            PdfPCell cellHeader24 = new PdfPCell(new Phrase("$" + (invoice.InvoiceGst), font2));
            cellHeader24.Border = 0;
            cellHeader24.PaddingTop = 120;
            cellHeader24.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable3.AddCell(cellHeader24);



            PdfPCell cellHeader25 = new PdfPCell(new Phrase("TOTAL", font10));
            cellHeader25.Border = 0;
            //cellHeader25.PaddingTop = -16;
            //cellHeader25.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            _headerTable3.AddCell(cellHeader25);

            PdfPCell cellHeader26 = new PdfPCell(new Phrase("$" + (invoice.InvoiceTotalInclGst), font5));
            cellHeader26.Border = 0;
            //cellHeader26.PaddingTop = 20;
            cellHeader26.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable3.AddCell(cellHeader26);


            if (invoice.InvoiceTotalInclGst < 0)
            {

                PdfPCell cellHeader27 = new PdfPCell(new Phrase("", font8));
                cellHeader27.Border = 0;
                cellHeader27.PaddingTop = 35;
                //cellHeader27.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                _headerTable3.AddCell(cellHeader27);
            }
            else
            {


                PdfPCell cellHeader27 = new PdfPCell(new Phrase("This invoice is payable   " + (invoice.DueDate).ToString("dd/MM/yyyy") ?? " ", font8));
                cellHeader27.Border = 0;
                cellHeader27.PaddingTop = 35;
                //cellHeader27.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                _headerTable3.AddCell(cellHeader27);
            }

            PdfPCell cellHeader28 = new PdfPCell(new Phrase("", font5));
            cellHeader28.Border = 0;
            //cellHeader28.PaddingTop = 20;
            cellHeader28.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _headerTable3.AddCell(cellHeader28);


            //PdfPCell cellHeader27 = new PdfPCell(new Phrase("For payment by EFT:", font4));
            //// cellHeader27.Border = 0;
            //cellHeader27.PaddingTop = 50;
            ////cellHeader27.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            //_headerTable3.AddCell(cellHeader27);
            PrintColumnText("For payment by EFT:", _headerTable3, font6, 0, null, 50, null);
            PrintColumnText("", _headerTable3, font6, 0, null, null, PdfPCell.ALIGN_RIGHT);

            PrintColumnText("Bank: ANZ Lane Cove", _headerTable3, font3, 0, null, 5, null);
            PrintColumnText("", _headerTable3, font7, 0, null, null, PdfPCell.ALIGN_RIGHT);

            PrintColumnText("BSB Number: 012 315", _headerTable3, font3, 0, null, null, null);
            PrintColumnText("", _headerTable3, font7, 0, null, null, PdfPCell.ALIGN_RIGHT);

            PrintColumnText("A/C Number: 2310 19964", _headerTable3, font3, 0, null, null, null);
            PrintColumnText("", _headerTable3, font7, 0, null, null, PdfPCell.ALIGN_RIGHT);

            PrintColumnText("A/C Name: Talman Pty Ltd", _headerTable3, font3, 0, null, null, null);
            PrintColumnText("", _headerTable3, font7, 0, null, null, PdfPCell.ALIGN_RIGHT);

            PrintColumnText("REF Number:", _headerTable3, font3, 0, null, null, null);
            PrintColumnText("", _headerTable3, font7, 0, null, null, PdfPCell.ALIGN_RIGHT);

            PrintColumnText("NB: If paying by EFT please remit the Invoice Number", _headerTable3, font4, 0, null, 5, null);
            PrintColumnText("", _headerTable3, font7, 0, null, null, PdfPCell.ALIGN_RIGHT);

            _document.Add(_headerTable3);

            /*PrintColumnText("Unit 3/7 Packard Avenue, Castle Hill NSW 21 54, Australia", _headerTable4, font11, 0, null, 10, PdfPCell.ALIGN_CENTER);


            PrintColumnText("ph: +61 2 8831 6391 email: admin@talman.com.au www.talman.com.au", _headerTable4, font11, 0, null, null, PdfPCell.ALIGN_CENTER);


            PrintColumnText("ABN: 72 001 967 184", _headerTable4, font11, 0, null, null, PdfPCell.ALIGN_CENTER);


            _document.Add(_headerTable4);*/



        }

        private void PrintColumnText(string text, PdfPTable pdfPTable, Font font, int? border, float? paddingLeft, float? paddingTop, int? align)
        {
            PdfPCell pdfPCell = new PdfPCell(new Phrase(text, font));
            if (border != null)
            {
                pdfPCell.Border = (int)border;
            }
            if (paddingTop != null)
            {
                pdfPCell.PaddingTop = (float)paddingTop;
            }
            if (paddingLeft != null)
            {
                pdfPCell.PaddingLeft = (float)paddingLeft;
            }
            if (align != null)
            {
                pdfPCell.HorizontalAlignment = (int)align;
            }

            pdfPTable.AddCell(pdfPCell);
        }



    }
    public partial class InvoiceFooter : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            PdfPTable footerTbl = new PdfPTable(1);
            footerTbl.SetWidths(new float[] { 100 });
            footerTbl.TotalWidth = 525;

            Font font1 = FontFactory.GetFont("verdena", 9, Font.NORMAL, new BaseColor(31, 73, 125));


            PdfPCell cellHeader1 = new PdfPCell(new Phrase("Unit 3/7 Packard Avenue, Castle Hill NSW 21 54, Australia", font1));
            cellHeader1.Border = 0;
            /* cellHeader1.PaddingTop = 90;*/
            cellHeader1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            footerTbl.AddCell(cellHeader1);

            PdfPCell cellHeader2 = new PdfPCell(new Phrase("ph: +61 2 8831 6391 email: admin@talman.com.au www.talman.com.au", font1));
            cellHeader2.Border = 0;
            /* cellHeader2.PaddingTop = 90;*/
            cellHeader2.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            footerTbl.AddCell(cellHeader2);

            PdfPCell cellHeader3 = new PdfPCell(new Phrase("ABN: 72 001 967 184", font1));
            cellHeader3.Border = 0;
            /* cellHeader3.PaddingTop = 90;*/
            cellHeader3.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            footerTbl.AddCell(cellHeader3);



            footerTbl.WriteSelectedRows(0, -1, 40, 40, writer.DirectContent);


        }
    }
}
