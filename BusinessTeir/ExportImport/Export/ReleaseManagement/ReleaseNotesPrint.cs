using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace BusinessTeir.ExportImport.Export.ReleaseManagemnet
{
    public class ReleaseNotesPrint : PdfPageEventHelper
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;
        public ReleaseNotesPrint(BusinessContext btx, localdbContext ctx, SignedInUserPrivilege signedInUserPrivilege)
        {
            this._btx = btx;
            this._ctx = ctx;
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        #region Declaration
        public Document _document;
        public PdfPTable _pdfTableHeading = new PdfPTable(1);
        public PdfPTable _PdfTableBody = new PdfPTable(1);
        public PdfPTable _headerTable = new PdfPTable(1);
        public PdfPCell _pdfPCell;

        public MemoryStream _memoryStream = new MemoryStream();
        #endregion
        public byte[] PrintReleaseNotes(List<SpModification> spModifications)
        {
            #region
            _document = new Document(PageSize.A4, 40f, 40f, 30f, 30f);
            _document.SetPageSize(PageSize.A4.Rotate());
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);
            _document.Open();
            //int quoteStatus = quote.FirstOrDefault()?.Status ?? 0;

            //writer.PageEvent = new QuotationFooter(quoteStatus);

            _pdfTableHeading.WidthPercentage = 100;
            _PdfTableBody.WidthPercentage = 100;
            _headerTable.WidthPercentage = 100;

            _pdfTableHeading.SetWidths(new float[] { 100f });
            _PdfTableBody.SetWidths(new float[] { 100f });
            _headerTable.SetWidths(new float[] { 100 });

            #endregion
            foreach (SpModification spModification in spModifications)
            {

                this.headerDetails(spModification);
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
        private void headerDetails(SpModification quote)
        {
            Font font1 = FontFactory.GetFont("verdena", 21.6f, Font.BOLD, new BaseColor(255, 255, 255));
            Font font2 = FontFactory.GetFont("verdena", 24, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font3 = FontFactory.GetFont("verdena", 22, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font4 = FontFactory.GetFont("verdena", 9, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font5 = FontFactory.GetFont("verdena", 10, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font6 = FontFactory.GetFont("verdena", 10, Font.BOLD, new BaseColor(31, 73, 125));
            Font urlFont = FontFactory.GetFont("verdena", 10, Font.UNDERLINE, new BaseColor(31, 73, 125));

            
                       

            

            PdfPCell cellHeading = new PdfPCell(new Phrase("Talman Modification Release Notes - 2024_2", font1));
            cellHeading.BackgroundColor = new BaseColor(67, 67, 67);
            cellHeading.MinimumHeight = 38f;
            cellHeading.PaddingTop = 3;
            cellHeading.VerticalAlignment = PdfPCell.ALIGN_CENTER;
            _pdfTableHeading.AddCell(cellHeading);
            
           
            _document.Add(_pdfTableHeading);

                   
        }       
    }
    //public partial class QuotationFooter : PdfPageEventHelper
    //{
    //    private int _quoteStatus;

    //    public QuotationFooter(int quoteStatus)
    //    {
    //        _quoteStatus = quoteStatus;
    //    }

    //    public override void OnEndPage(PdfWriter writer, Document document)
    //    {
    //        Font item = FontFactory.GetFont("Calibri", 8, Font.NORMAL, new BaseColor(31, 73, 125));
    //        Font urlFont = FontFactory.GetFont("Calibri", 8, Font.UNDERLINE, new BaseColor(0, 0, 255));

    //        var dateAndTime = DateTime.Now;
    //        PdfPTable footerTbl = new PdfPTable(1);
    //        footerTbl.SetWidths(new float[] { 100 });
    //        footerTbl.TotalWidth = 525;

    //        PdfPTable footerTbl1 = new PdfPTable(1);
    //        footerTbl1.SetWidths(new float[] { 100 });
    //        footerTbl1.TotalWidth = 525;

    //        PdfPCell cell1 = new PdfPCell(new Phrase("Unit 3, 7 Packard Avenue Castle Hill 2154 NSW Australia", item));
    //        cell1.Border = 0;
    //        cell1.HorizontalAlignment = Element.ALIGN_CENTER;
    //        cell1.PaddingTop = 10;
    //        footerTbl.AddCell(cell1);

    //        Phrase contactInfoPhrase = new Phrase();
    //        contactInfoPhrase.Add(new Chunk("ph: +61 (02) 8831 6391 fax: +61 (02) 8212 5586 ", item));
    //        contactInfoPhrase.Add(new Chunk("www.talman.com.au", urlFont));
    //        contactInfoPhrase.Add(new Chunk(" ABN 72 001 967 184", item));

    //        PdfPCell cell2 = new PdfPCell(new Phrase(contactInfoPhrase));
    //        cell2.Border = 0;
    //        cell2.HorizontalAlignment = Element.ALIGN_CENTER;
    //        cell2.PaddingTop = 20;
    //        footerTbl1.AddCell(cell2);

    //        string path = null;
    //        string filePath = "C:/inetpub/wwwroot/Angular_Projects_Templates/Talman_Crm_Template/footer.png";
    //        path = filePath;
    //        string imgCombine = System.IO.Path.Combine(filePath);
    //        Image img1 = Image.GetInstance(imgCombine);
    //        img1.SetAbsolutePosition(0, -2);
    //        document.Add(img1);

    //        footerTbl.WriteSelectedRows(0, -1, 40, 40, writer.DirectContent);
    //        footerTbl1.WriteSelectedRows(0, -1, 40, 40, writer.DirectContent);

    //        //Add watermark conditionally
    //        if (_quoteStatus == 1 || _quoteStatus == 2)
    //        {
    //            PdfContentByte under = writer.DirectContentUnder;
    //            Font watermarkFont = FontFactory.GetFont("Calibri", 30, Font.BOLD, new BaseColor(200, 200, 200));
    //            Phrase watermarkPhrase = new Phrase("DRAFT", watermarkFont);
    //            ColumnText.ShowTextAligned(under, Element.ALIGN_CENTER, watermarkPhrase,
    //                                       297.5f, 421, 0); // Position and rotate the text
    //        }
    //    }
    //}

}
