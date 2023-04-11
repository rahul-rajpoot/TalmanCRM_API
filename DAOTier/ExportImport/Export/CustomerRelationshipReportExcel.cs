
using System.IO;
using System.Text;
using System.Xml.Linq;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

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
        public PdfPTable _pdfTable = new PdfPTable(5);
        public PdfPTable _pdfMinutesTable = new PdfPTable(2);
        public PdfPTable _pdfMeetingTable = new PdfPTable(2);

        public PdfPCell _pdfPCell;
        public PdfPCell _pdfMinutesPCell;
        public PdfPCell _pdfMeetingPCell;

        public MemoryStream _memoryStream = new MemoryStream();

        #endregion
        public byte[] ExecuteInvoicePdf(string data)
        {
            #region
            _document = new Document(PageSize.A4, 60f, 60f, 70f, 70f);
            _document.SetPageSize(PageSize.A4);
            //  _document.SetMargins(10f,10f, 1f, 1f);
            PdfPCell _pdfMinutesPCell = new PdfPCell(new Phrase("red cell"));
            _pdfMinutesPCell.BackgroundColor = BaseColor.Red;
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);

            _document.Open();
            _pdfTable.WidthPercentage = 100;
            _pdfMinutesTable.WidthPercentage = 100;
            _pdfMeetingTable.WidthPercentage = 100;

            _pdfTable.SetWidths(new float[] { 12f, 13f, 50f, 15f, 13f });
            _pdfMinutesTable.SetWidths(new float[] { 11f, 50f });
            _pdfMeetingTable.SetWidths(new float[] { 32f, 90f });
            #endregion
            
            this.ReportAction(data);
            _document.Close();
            return _memoryStream.ToArray();
        }

        public void ReportAction(string invoicenumber)
        {
            _document.NewPage();
            //iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(255, 255, 255));

            //PdfPCell cellTest1 = new PdfPCell(new Phrase("Item", myFont1));
            //PdfPCell cellTest2 = new PdfPCell(new Phrase("Who", myFont1));
            //PdfPCell cellTest3 = new PdfPCell(new Phrase("What", myFont1));
            //PdfPCell cellTest4 = new PdfPCell(new Phrase("When", myFont1));
            //PdfPCell cellTest5 = new PdfPCell(new Phrase("Status", myFont1));
            //cellTest1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            //cellTest2.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            //cellTest3.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            //cellTest4.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            //cellTest5.HorizontalAlignment = PdfPCell.ALIGN_CENTER;

            //cellTest1.BackgroundColor = new BaseColor(238, 29, 37);
            //cellTest2.BackgroundColor = new BaseColor(238, 29, 37);
            //cellTest3.BackgroundColor = new BaseColor(238, 29, 37);
            //cellTest4.BackgroundColor = new BaseColor(238, 29, 37);
            //cellTest5.BackgroundColor = new BaseColor(238, 29, 37);

            //cellTest1.MinimumHeight = 30f;
            //cellTest2.MinimumHeight = 30f;
            //cellTest3.MinimumHeight = 30f;
            //cellTest4.MinimumHeight = 30f;
            //cellTest5.MinimumHeight = 30f;

            //_pdfTable.AddCell(cellTest1);
            //_pdfTable.AddCell(cellTest2);
            //_pdfTable.AddCell(cellTest3);
            //_pdfTable.AddCell(cellTest4);
            //_pdfTable.AddCell(cellTest5);

            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            _document.Add(new Paragraph("Invoice Details\r\n\n", myFont));
        }
    }
}