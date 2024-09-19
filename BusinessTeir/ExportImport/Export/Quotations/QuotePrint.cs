using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using static NPOI.HSSF.Util.HSSFColor;

namespace BusinessTeir.ExportImport.Export.Invoicing
{
    public class QuotePrint : PdfPageEventHelper
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;
        public QuotePrint(BusinessContext btx, localdbContext ctx, SignedInUserPrivilege signedInUserPrivilege)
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
        public PdfPCell _pdfPCell;

        public MemoryStream _memoryStream = new MemoryStream();
        #endregion
        public byte[] PrintQuote(List<Quotation> quote)
        {
            #region
            _document = new Document(PageSize.A4, 68f, 50f, 30f, 30f);
            _document.SetPageSize(PageSize.A4);
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);
            _document.Open();
            int quoteStatus = quote.FirstOrDefault()?.Status ?? 0;

            writer.PageEvent = new QuotationFooter(quoteStatus, _btx);

            _pdfTableDetails.WidthPercentage = 100;
            _PdfTableBody.WidthPercentage = 100;
            _headerTable.WidthPercentage = 100;

            _pdfTableDetails.SetWidths(new float[] { 7f, 93f });
            _PdfTableBody.SetWidths(new float[] { 100f });
            _headerTable.SetWidths(new float[] { 100 });

            #endregion
            foreach (Quotation quotation in quote) {

                this.headerDetails(quotation, writer);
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

        public static string FormatDateWithOrdinal(DateTime? date)
        {
            if (!date.HasValue)
                return "";

            int day = date.Value.Day;
            string month = date.Value.ToString("MMMM");
            string year = date.Value.ToString("yyyy");
            string ordinalSuffix = GetOrdinalSuffix(day);
            return $"{day}{ordinalSuffix} {month}, {year}";
        }
        private void headerDetails(Quotation quote, PdfWriter writer)
        {
            Font font1 = FontFactory.GetFont("verdena", 23, Font.BOLD, new BaseColor(31, 73, 125));
            Font font2 = FontFactory.GetFont("verdena", 24, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font3 = FontFactory.GetFont("verdena", 22, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font4 = FontFactory.GetFont("verdena", 9, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font5 = FontFactory.GetFont("verdena", 10, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font6 = FontFactory.GetFont("verdena", 10, Font.BOLD, new BaseColor(31, 73, 125));
            Font urlFont = FontFactory.GetFont("verdena", 10, Font.UNDERLINE, new BaseColor(31, 73, 125));

            SpClient client = _btx.GetClientManager().GetClientRepository().GetByCuRecno((int)quote.CuRecNo);

            SpContact contact = _btx.GetSpContactsManager().GetContactRepository().Get((int)quote.CuCtRecno);

            SpStaff staff = _btx.GetSpStaffManager().GetStaffRepository().Get((int)quote.CreatedBy);

            DocumentPrintTemplate documentPrintTemplate = this._btx.GetDocumentPrintTemplatesManager().GetDocumentPrintTemplatesRepository().getDetails("QuoteLogo");
            Image companyLogo = Image.GetInstance(documentPrintTemplate.TemplateFileBody);

            PdfContentByte cb = writer.DirectContent;

            if (companyLogo != null)
            {
                // Set the absolute position of the image
                companyLogo.SetAbsolutePosition(320, 720);

                // Add the image to the PdfContentByte with its actual size
                cb.AddImage(companyLogo);
            }

            PdfPCell cellHeader1 = new PdfPCell(new Phrase("QUOTE " + (quote.QuoteNo ?? ""), font1));
            cellHeader1.Border = 0;
            cellHeader1.PaddingTop = 135;
            _headerTable.AddCell(cellHeader1);
          
            PdfPCell cellHeader2 = new PdfPCell(new Phrase(client.CuName, font2));
            cellHeader2.Border = 0;
            cellHeader2.PaddingTop = 15;
            _headerTable.AddCell(cellHeader2);

            PdfPCell cellHeader3 = new PdfPCell(new Phrase(quote.Title ?? "", font3));
            cellHeader3.Border = 0;
            cellHeader3.PaddingTop = 15;
            _headerTable.AddCell(cellHeader3);

            _document.Add(_headerTable);

            PdfPCell cellTo = new PdfPCell(new Phrase("To:", font4));
            cellTo.Border = 0;
            cellTo.PaddingTop = 40;
            _pdfTableDetails.AddCell(cellTo);

            PdfPCell cellToData = new PdfPCell(new Phrase(contact.CtName ?? "", font4));
            cellToData.Border = 0;
            cellToData.PaddingTop = 40;
            _pdfTableDetails.AddCell(cellToData);

            PdfPCell cellFrom = new PdfPCell(new Phrase("From:", font4));
            cellFrom.Border = 0;
            cellFrom.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellFrom);

            PdfPCell cellFromData = new PdfPCell(new Phrase(staff.SfName.ToString() ?? "", font4));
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

            DateTime? quotationDate = quote.QuotationDate;
            string formattedDate = FormatDateWithOrdinal(quotationDate);
            PdfPCell cellDateValue = new PdfPCell(new Phrase(formattedDate, font4));
            cellDateValue.Border = 0;
            cellDateValue.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellDateValue);

            PdfPCell cellRef = new PdfPCell(new Phrase("Ref:", font4));
            cellRef.Border = 0;
            cellRef.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellRef);

            PdfPCell cellRefValue = new PdfPCell(new Phrase("SR "+quote.SrRecno??"", font5));
            cellRefValue.Border = 0;
            cellRefValue.PaddingTop = 5;
            _pdfTableDetails.AddCell(cellRefValue);

            //PdfPCell cellRe = new PdfPCell(new Phrase("Re:", font4));
            //cellRe.Border = 0;
            //cellRe.PaddingTop = 5;
            //_pdfTableDetails.AddCell(cellRe);

            //PdfPCell cellReValue = new PdfPCell(new Phrase("QUOTE NO: "+(quote.QuoteNo ?? "") , font5));
            //cellReValue.Border = 0;
            //cellReValue.PaddingTop = 5;
            //_pdfTableDetails.AddCell(cellReValue);

            _document.Add(_pdfTableDetails);

            PdfPCell cellProjTitle = new PdfPCell(new Phrase("Project Title", font6));
            cellProjTitle.Border = 0;
            cellProjTitle.PaddingTop = 30;
            _PdfTableBody.AddCell(cellProjTitle);

            PdfPCell cellProjTitleValue = new PdfPCell(new Phrase(quote.Title ?? "", font5));
            cellProjTitleValue.Border = 0;
            cellProjTitleValue.PaddingTop = 10;
            _PdfTableBody.AddCell(cellProjTitleValue);

            PdfPCell cellFunDesc = new PdfPCell(new Phrase("Functional Description", font6));
            cellFunDesc.Border = 0;
            cellFunDesc.PaddingTop = 10;
            _PdfTableBody.AddCell(cellFunDesc);

            PdfPCell cellFunDesc1 = new PdfPCell(new Phrase(quote.Description ?? "", font5));
            cellFunDesc1.Border = 0;
            cellFunDesc1.PaddingTop = 10;
            _PdfTableBody.AddCell(cellFunDesc1);

            _document.Add(_PdfTableBody);            

            PdfPTable costDeliveryTable = new PdfPTable(1);
            costDeliveryTable.WidthPercentage = 100;

            PdfPCell cellCostHeader = new PdfPCell(new Phrase("COST DELIVERY & TERMS", font6));
            cellCostHeader.Border = 0;
            cellCostHeader.PaddingTop = 30;
            costDeliveryTable.AddCell(cellCostHeader);

            if (client.CuCtry.Trim() == "AUST")
            {              
                PdfPCell cellCostDetails = new PdfPCell(new Phrase("Total for program - initial discussions testing and delivery:       AUD $" + quote.Charges + "  + GST  ", font5));
                cellCostDetails.Border = 0;
                cellCostDetails.PaddingTop = 10;
                costDeliveryTable.AddCell(cellCostDetails);

            }
            else
            {
                PdfPCell cellCostDetails = new PdfPCell(new Phrase("Total for program - initial discussions testing and delivery:       AUD $" + quote.Charges, font5));
                cellCostDetails.Border = 0;
                cellCostDetails.PaddingTop = 10;
                costDeliveryTable.AddCell(cellCostDetails);
            }
            

            PdfPCell cellDeliveryHeader = new PdfPCell(new Phrase("Delivery", font6));
            cellDeliveryHeader.Border = 0;
            cellDeliveryHeader.PaddingTop = 10;
            costDeliveryTable.AddCell(cellDeliveryHeader);

            PdfPCell cellDeliveryDetails = new PdfPCell(new Phrase("Your prompt acceptance will see delivery in approximately "+quote.DeliveryDays + " business days from receipt of your acceptance.", font5));
            cellDeliveryDetails.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellDeliveryDetails.Border = 0;
            cellDeliveryDetails.PaddingTop = 10;
            costDeliveryTable.AddCell(cellDeliveryDetails);

            _document.Add(costDeliveryTable);

            //_document.NewPage();

            PdfPTable termsTable = new PdfPTable(1);
            termsTable.WidthPercentage = 100;

            PdfPCell cellTerm = new PdfPCell(new Phrase("TERMS", font6));
            cellTerm.Border = 0;
            cellTerm.PaddingTop = 12;
            //cellTerm.PaddingLeft = 30;
            termsTable.AddCell(cellTerm);

            PdfPCell cellTerm1 = new PdfPCell(new Phrase("•    THE PRICES QUOTED ARE IN AUSTRALIAN DOLLARS", font5));
            cellTerm1.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTerm1.Border = 0;
            cellTerm1.PaddingTop = 12;
            termsTable.AddCell(cellTerm1);

            PdfPCell cellTerm2 = new PdfPCell(new Phrase("•    This quote is valid for 30 days.", font5));
            cellTerm2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTerm2.Border = 0;
            termsTable.AddCell(cellTerm2);

            PdfPCell cellTerm3 = new PdfPCell(new Phrase("•    To accept this quotation, please email this page back to Talman at", font5));
            cellTerm3.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTerm3.Border = 0;
            termsTable.AddCell(cellTerm3);

            PdfPCell cellTerm4 = new PdfPCell(new Phrase("quotes@talman.com.au", urlFont));
            cellTerm4.Border = 0;
            cellTerm4.PaddingLeft = 18f;
            termsTable.AddCell(cellTerm4);

            PdfPCell cellTerm5 = new PdfPCell(new Phrase("Noting: ‘We accept the above quotation’.", font5));
            cellTerm5.Border = 0;
            cellTerm5.PaddingTop = 12;
            cellTerm5.PaddingLeft = 67;
            termsTable.AddCell(cellTerm5);

            PdfPCell cellTerm6 = new PdfPCell(new Phrase("•     Later changes to the specification may result in the need to re-quote this project.", font5));
            cellTerm6.Border = 0;
            cellTerm6.PaddingTop = 12;
            termsTable.AddCell(cellTerm6);

            PdfPCell cellTerm7 = new PdfPCell(new Phrase("•     Unless specifically advised otherwise, amounts over $ 1,000 require a 50%", font6));
            cellTerm7.Border = 0;
            termsTable.AddCell(cellTerm7);

            PdfPCell cellTerm8 = new PdfPCell(new Phrase("deposit on acceptance. Work will commence on receipt of this deposit.", font6));
            cellTerm8.Border = 0;
            cellTerm8.PaddingLeft = 19;
            termsTable.AddCell(cellTerm8);

            PdfPCell cellTerm9 = new PdfPCell(new Phrase("•     Cancellation of this acceptance will result in charges for the work completed to date.", font5));
            cellTerm9.Border = 0;
            termsTable.AddCell(cellTerm9);

            PdfPCell cellTerm10 = new PdfPCell(new Phrase("•     Should the project require client acceptance testing and the client is unable to conduct", font5));
            cellTerm10.Border = 0;
            termsTable.AddCell(cellTerm10);

            PdfPCell cellTerm11 = new PdfPCell(new Phrase("this testing within 30 days from delivery of software, then from an accounting/billing", font5));
            cellTerm11.Border = 0;
            cellTerm11.PaddingLeft = 19;
            termsTable.AddCell(cellTerm11);

            PdfPCell cellTerm12 = new PdfPCell(new Phrase("point of view the project will be deemed completed and an invoice will be issued for", font5));
            cellTerm12.Border = 0;
            cellTerm12.PaddingLeft = 19;
            termsTable.AddCell(cellTerm12);

            PdfPCell cellTerm13 = new PdfPCell(new Phrase("any outstanding amounts.", font5));
            cellTerm13.Border = 0;
            cellTerm13.PaddingLeft = 19;
            termsTable.AddCell(cellTerm13);

            _document.Add(termsTable);           
        }       
    }
    public partial class QuotationFooter : PdfPageEventHelper
    {
        private int _quoteStatus;
        private BusinessContext _btx;
        public QuotationFooter(int quoteStatus, BusinessContext btx)
        {
            _quoteStatus = quoteStatus;
            _btx = btx;
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            Font item = FontFactory.GetFont("Calibri", 8, Font.NORMAL, new BaseColor(31, 73, 125));
            Font urlFont = FontFactory.GetFont("Calibri", 8, Font.UNDERLINE, new BaseColor(0, 0, 255));

            var dateAndTime = DateTime.Now;
            PdfPTable footerTbl = new PdfPTable(1);
            footerTbl.SetWidths(new float[] { 100 });
            footerTbl.TotalWidth = 525;

            PdfPTable footerTbl1 = new PdfPTable(1);
            footerTbl1.SetWidths(new float[] { 100 });
            footerTbl1.TotalWidth = 525;

            PdfPCell cell1 = new PdfPCell(new Phrase("Unit 3, 7 Packard Avenue Castle Hill 2154 NSW Australia", item));
            cell1.Border = 0;
            cell1.HorizontalAlignment = Element.ALIGN_CENTER;
            cell1.PaddingTop = 10;
            footerTbl.AddCell(cell1);

            Phrase contactInfoPhrase = new Phrase();
            contactInfoPhrase.Add(new Chunk("ph: +61 (02) 8831 6391 fax: +61 (02) 8212 5586 ", item));
            contactInfoPhrase.Add(new Chunk("www.talman.com.au", urlFont));
            contactInfoPhrase.Add(new Chunk(" ABN 72 001 967 184", item));

            PdfPCell cell2 = new PdfPCell(new Phrase(contactInfoPhrase));
            cell2.Border = 0;
            cell2.HorizontalAlignment = Element.ALIGN_CENTER;
            cell2.PaddingTop = 20;
            footerTbl1.AddCell(cell2);

            DocumentPrintTemplate documentPrintTemplate = this._btx.GetDocumentPrintTemplatesManager().GetDocumentPrintTemplatesRepository().getDetails("QuoteFooter");
            Image companyLogo = Image.GetInstance(documentPrintTemplate.TemplateFileBody);

            PdfContentByte cb = writer.DirectContent;

            if (companyLogo != null)
            {
                // Set the absolute position of the image
                companyLogo.SetAbsolutePosition(0, -2);

                // Add the image to the PdfContentByte with its actual size
                cb.AddImage(companyLogo);
            }

            footerTbl.WriteSelectedRows(0, -1, 40, 40, writer.DirectContent);
            footerTbl1.WriteSelectedRows(0, -1, 40, 40, writer.DirectContent);

            //Add watermark conditionally
            if (_quoteStatus == 1 || _quoteStatus == 2)
            {
                PdfContentByte under = writer.DirectContentUnder;
                Font watermarkFont = FontFactory.GetFont("Calibri", 100, Font.BOLD, new BaseColor(200, 200, 200));
                Phrase watermarkPhrase = new Phrase("DRAFT", watermarkFont);
                ColumnText.ShowTextAligned(under, Element.ALIGN_CENTER, watermarkPhrase,
                                           297.5f, 421, 0); // Position and rotate the text
            }
        }
    }

}
