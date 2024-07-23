using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.xml;
using NPOI.SS.UserModel;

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
        public PdfPTable _footerPara2 = new PdfPTable(2);
        public PdfPTable _footerPara = new PdfPTable(1);
        public PdfPTable _headerTable = new PdfPTable(1);
        public PdfPTable _detailTable = new PdfPTable(6);
        public PdfPCell _pdfPCell;

        public MemoryStream _memoryStream = new MemoryStream();
        #endregion
        public byte[] PrintInvoice(List<SpInvoice> invoice)
        {
            #region
            _document = new Document(PageSize.A4, 68f, 50f, 30f, 30f);
            _document.SetPageSize(PageSize.A4);
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);
            _document.Open();

             writer.PageEvent = new InvoiceFooter();

            _pdfTableDetails.WidthPercentage = 100;
            _PdfTableBody.WidthPercentage = 100;
            _footerPara2.WidthPercentage = 100;
            _footerPara.WidthPercentage = 100;
            _headerTable.WidthPercentage = 100;
            _detailTable.WidthPercentage = 100;

            _pdfTableDetails.SetWidths(new float[] { 7f, 93f });
            _footerPara.SetWidths(new float[] { 100f });
            _PdfTableBody.SetWidths(new float[] { 100f });
            _footerPara2.SetWidths(new float[] { 10f, 90f });
            _headerTable.SetWidths(new float[] { 100 });
            _detailTable.SetWidths(new float[] { 8f, 17f, 14f, 14f, 14f, 33f });


            #endregion
            foreach (SpInvoice spInvoice in invoice) {

                this.headerDetails(spInvoice);
            }            
            _document.Close();
            return _memoryStream.ToArray();
        }
        private void headerDetails(SpInvoice invoice)
        {
            Font font1 = FontFactory.GetFont("verdena", 23, Font.BOLD, new BaseColor(31, 73, 125));
            Font font2 = FontFactory.GetFont("verdena", 24, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font3 = FontFactory.GetFont("verdena", 22, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font4 = FontFactory.GetFont("verdena", 9, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font5 = FontFactory.GetFont("verdena", 10, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font6 = FontFactory.GetFont("verdena", 10, Font.BOLD, new BaseColor(31, 73, 125));


            string path1 = null;
            string filePath1 = "C:/inetpub/wwwroot/Angular_Projects_Templates/Talman_Crm_Template/talman-logo.png";
            path1 = filePath1;
            string imgCombine1 = System.IO.Path.Combine(filePath1);
            iTextSharp.text.Image img1 = iTextSharp.text.Image.GetInstance(imgCombine1);
            img1.SetAbsolutePosition(420, 670);
            _document.Add(img1);

            PdfPCell cellHeader1 = new PdfPCell(new Phrase("QUOTE QU7077-a", font1));
            cellHeader1.Border = 0;
            cellHeader1.PaddingTop = 90;
            _headerTable.AddCell(cellHeader1);

            PdfPCell cellHeader2 = new PdfPCell(new Phrase("Quality Wool Pty Ltd", font2));
            cellHeader2.Border = 0;
            cellHeader2.PaddingTop = 15;
            _headerTable.AddCell(cellHeader2);

            PdfPCell cellHeader3 = new PdfPCell(new Phrase("Changes To Account Sales Report", font3));
            cellHeader3.Border = 0;
            cellHeader3.PaddingTop = 15;
            _headerTable.AddCell(cellHeader3);

            _document.Add(_headerTable);

            PdfPCell cellTo = new PdfPCell(new Phrase("To:", font4));
            cellTo.Border = 0;
            cellTo.PaddingTop = 15;
            _pdfTableDetails.AddCell(cellTo);

            PdfPCell cellToData = new PdfPCell(new Phrase("Corné Van Wyk", font4));
            cellToData.Border = 0;
            cellToData.PaddingTop = 15;
            _pdfTableDetails.AddCell(cellToData);

            PdfPCell cellFrom = new PdfPCell(new Phrase("From:", font4));
            cellFrom.Border = 0;
            cellFrom.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellFrom);

            PdfPCell cellFromData = new PdfPCell(new Phrase("Vivek Kulshreshtha", font4));
            cellFromData.Border = 0;
            cellFromData.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellFromData);

            PdfPCell cellCC = new PdfPCell(new Phrase("CC:", font4));
            cellCC.Border = 0;
            cellCC.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellCC);

            PdfPCell cellCCValue = new PdfPCell(new Phrase("Quotes, Kelly Devine", font4));
            cellCCValue.Border = 0;
            cellCCValue.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellCCValue);

            PdfPCell cellDate = new PdfPCell(new Phrase("Date:", font4));
            cellDate.Border = 0;
            cellDate.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellDate);

            PdfPCell cellDateValue = new PdfPCell(new Phrase(invoice.InRecno.ToString("dd-MMMM-yy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), font4));
            cellDateValue.Border = 0;
            cellDateValue.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellDateValue);

            PdfPCell cellRef = new PdfPCell(new Phrase("Ref:", font4));
            cellRef.Border = 0;
            cellRef.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellRef);

            PdfPCell cellRefValue = new PdfPCell(new Phrase("SR 106971", font5));
            cellRefValue.Border = 0;
            cellRefValue.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellRefValue);

            PdfPCell cellRe = new PdfPCell(new Phrase("Re:", font4));
            cellRe.Border = 0;
            cellRe.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellRe);

            PdfPCell cellReValue = new PdfPCell(new Phrase("QUOTE NO: " + invoice.InRecno, font5));
            cellReValue.Border = 0;
            cellReValue.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellReValue);

            _document.Add(_pdfTableDetails);

            PdfPCell cellProjTitle = new PdfPCell(new Phrase("     1.  PROJECT TITLE & DESIGNATOR", font5));
            cellProjTitle.Border = 0;
            cellProjTitle.PaddingTop = 10;
            _PdfTableBody.AddCell(cellProjTitle);

            PdfPCell cellProjTitleValue = new PdfPCell(new Phrase("          Changes to Account Sales  Report (WPCR1301QB)", font5));
            cellProjTitleValue.Border = 0;
            cellProjTitleValue.PaddingTop = 10;
            _PdfTableBody.AddCell(cellProjTitleValue);

            PdfPCell cellFunDesc = new PdfPCell(new Phrase("     2.  FUNCTIONAL DESCRIPTION", font5));
            cellFunDesc.Border = 0;
            cellFunDesc.PaddingTop = 10;
            _PdfTableBody.AddCell(cellFunDesc);

            PdfPCell cellFunDescA1 = new PdfPCell(new Phrase("          a)    Talman will make changes to the A ccount Sales Report (WPCR1301QB) found in", font5));
            cellFunDescA1.Border = 0;
            cellFunDescA1.PaddingTop = 10;
            _PdfTableBody.AddCell(cellFunDescA1);

            PdfPCell cellFunDescA2 = new PdfPCell(new Phrase("                 the Creditor Payments program. In the Charges Description section Talman will ", font5));
            cellFunDescA2.Border = 0;
            cellFunDescA2.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescA2);

            PdfPCell cellFunDescA3 = new PdfPCell(new Phrase("                 add the GST excluding amount, the GST applied and the total charge inclusive of", font5));
            cellFunDescA3.Border = 0;
            cellFunDescA3.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescA3);

            PdfPCell cellFunDescA4 = new PdfPCell(new Phrase("                 GST. This is per line item  for each charge. These fields will also be added to the", font5));
            cellFunDescA4.Border = 0;
            cellFunDescA4.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescA4);

            PdfPCell cellFunDescA5 = new PdfPCell(new Phrase("                 Total Charges  section. R emove EFT details.", font5));
            cellFunDescA5.Border = 0;
            cellFunDescA5.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescA5);

            PdfPCell cellFunDescB1 = new PdfPCell(new Phrase("          b)    As per client image,  in the Proceeds  section at  the t op:", font5));
            cellFunDescB1.Border = 0;
            cellFunDescB1.PaddingTop = 10;
            _PdfTableBody.AddCell(cellFunDescB1);

            PdfPCell cellFunDescB2 = new PdfPCell(new Phrase("                 Move Greasy KG to the left, next to proceeds line items ", font5));
            cellFunDescB2.Border = 0;
            cellFunDescB2.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescB2);

            PdfPCell cellFunDescB3 = new PdfPCell(new Phrase("                 Add three columns, GST exc, GST, GST inc in line with the proceeds heading ", font5));
            cellFunDescB3.Border = 0;
            cellFunDescB3.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescB3);

            PdfPCell cellFunDescB4 = new PdfPCell(new Phrase("                 Move the proceeds amount to line up with GST EXC heading. Change $ to GST exc ", font5));
            cellFunDescB4.Border = 0;
            cellFunDescB4.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescB4);

            PdfPCell cellFunDescB5 = new PdfPCell(new Phrase("                 And GST component to 2 decimal places", font5));
            cellFunDescB5.Border = 0;
            cellFunDescB5.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescB5);

            PdfPCell cellFunDescC1 = new PdfPCell(new Phrase("          c)    Formatting changes as follows:", font5));
            cellFunDescC1.Border = 0;
            cellFunDescC1.PaddingTop = 10;
            _PdfTableBody.AddCell(cellFunDescC1);

            PdfPCell cellFunDescC2 = new PdfPCell(new Phrase("                 Move n et proceeds down and to the right ", font5));
            cellFunDescC2.Border = 0;
            cellFunDescC2.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescC2);

            PdfPCell cellFunDescC3 = new PdfPCell(new Phrase("                 Remove gross proceeds line ", font5));
            cellFunDescC3.Border = 0;
            cellFunDescC3.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescC3);

            PdfPCell cellFunDescC4 = new PdfPCell(new Phrase("                 Change  ‘proceeds’ to ‘gross proceeds’ ", font5));
            cellFunDescC4.Border = 0;
            cellFunDescC4.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescC4);

            PdfPCell cellFunDescC5 = new PdfPCell(new Phrase("                 Remove 10% GST on changes", font5));
            cellFunDescC5.Border = 0;
            cellFunDescC5.PaddingTop = 4;
            _PdfTableBody.AddCell(cellFunDescC5);

            PdfPCell cellFunDescC6 = new PdfPCell(new Phrase("                 Talman will test and deliver the report to Quality Wool. ", font5));
            cellFunDescC6.Border = 0;
            cellFunDescC6.PaddingTop = 12;
            _PdfTableBody.AddCell(cellFunDescC6);

            _document.Add(_PdfTableBody);

            //this.addCostDeliveryTerms();

            //Font font5 = FontFactory.GetFont("verdena", 10, Font.NORMAL, new BaseColor(31, 73, 125));
            //Font font6 = FontFactory.GetFont("verdena", 10, Font.BOLD, new BaseColor(31, 73, 125));

            //PdfPTable costDeliveryTable = new PdfPTable(1);
            //costDeliveryTable.WidthPercentage = 100;

            //PdfPCell cellCostHeader = new PdfPCell(new Phrase("COST DELIVERY & TERMS", font6));
            //cellCostHeader.Border = 0;
            //cellCostHeader.PaddingTop = 30;
            //costDeliveryTable.AddCell(cellCostHeader);

            //PdfPCell cellCostDetails = new PdfPCell(new Phrase("Total for program- initial discussions testing and delivery:       AUD $"+ invoice.InChgdate + " GST", font5));
            //cellCostDetails.Border = 0;
            //cellCostDetails.PaddingTop = 10;
            //costDeliveryTable.AddCell(cellCostDetails);

            //PdfPCell cellDeliveryHeader = new PdfPCell(new Phrase("Delivery", font6));
            //cellDeliveryHeader.Border = 0;
            //cellDeliveryHeader.PaddingTop = 10;
            //costDeliveryTable.AddCell(cellDeliveryHeader);

            //PdfPCell cellDeliveryDetails = new PdfPCell(new Phrase("Your prompt acceptance will see delivery in approximately 3 weeks from receipt of your acceptance.", font5));
            //cellDeliveryDetails.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            //cellDeliveryDetails.Border = 0;
            //cellDeliveryDetails.PaddingTop = 10;
            //costDeliveryTable.AddCell(cellDeliveryDetails);

            //_document.Add(costDeliveryTable);

            //_document.Add(new Paragraph("\n\nTerms\n\n", font6));

            //_document.Add(new Paragraph(" •     THE PRICES QUOTED ARE IN AUSTRALIAN DOLLARS", font5));
            //_document.Add(new Paragraph(" •     This quote is valid for 30 days.", font5));
            //_document.Add(new Paragraph(" •     To accept this quotation, please email this page back to Talman at \n         quotes@talman.com.au \n\n", font5));
            //_document.Add(new Paragraph("                  Noting: ‘We accept the above quotation’.\n\n", font5));
            //_document.Add(new Paragraph(" •     Later changes to the specification may result in the need to re-quote this project.", font5));
            //_document.Add(new Paragraph(" •     Unless specifically advised otherwise, amounts over $1,000 require a 50% \n        deposit on acceptance. Work will commence on receipt of this deposit.", font6));
            //_document.Add(new Paragraph(" •     Cancellation of this acceptance will result in charges for the work completed to date.", font5));
            //_document.Add(new Paragraph(" •     Should the project require client acceptance testing and the client is unable to conduct\n         this testing within 30 days from delivery of software, then from an accounting/billing point\n         of view the project will be deemed completed and an invoice will be issued for any\n         outstanding amounts.", font5));

        }
    }
    public partial class InvoiceFooter : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document document)
        {

            Font item = FontFactory.GetFont("HELVETICA", 6, Font.NORMAL, new BaseColor(0, 0, 0));
            Font pageNo = FontFactory.GetFont("HELVETICA", 8, Font.NORMAL, new BaseColor(0, 0, 0));
            //  String text = "Page " + writer.PageNumber + " of ";
            var dateAndTime = DateTime.Now;
            PdfPTable footerTbl = new PdfPTable(1);
            footerTbl.SetWidths(new float[] { 100 });
            footerTbl.TotalWidth = 525;

            //PdfPCell cell = new PdfPCell(new Phrase("Unit 3, 7 Packard Avenue Castle Hill 2154 NSW Australia\nph: +61 (02) 8831 6391 fax: +61 (02) 8212 5586 www.talman.com.au ABN 72 001 967 184", item));
            //cell.Border = 0;
            //cell.HorizontalAlignment = Element.ALIGN_CENTER;
            //cell.BorderWidthTop = 1;
            //footerTbl.AddCell(cell);            


            string path = null;
            string filePath = "C:/inetpub/wwwroot/Angular_Projects_Templates/Talman_Crm_Template/footer-1.png";
            path = filePath;
            string imgCombine = System.IO.Path.Combine(filePath);
            Image img1 = Image.GetInstance(imgCombine);
            img1.SetAbsolutePosition(0, 0);
            document.Add(img1);


            footerTbl.WriteSelectedRows(0, -1, 40, 40, writer.DirectContent);
        }
    }
}
