using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using NPOI.SS.UserModel;
using static NPOI.HSSF.Util.HSSFColor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BusinessTeir.ExportImport.Export.Client
{
    public class CustomerSlaTimes : PdfPageEventHelper
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;
        public CustomerSlaTimes(BusinessContext btx, localdbContext ctx, SignedInUserPrivilege signedInUserPrivilege)
        {
            this._btx = btx;
            this._ctx = ctx;
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        #region Declaration
        public Document _document;

        public PdfPCell _pdfPCell;

        public MemoryStream _memoryStream = new MemoryStream();
        #endregion
        public string ConvertDecimalMinutesToTimeFormat(double decimalMinutes)
        {
            int hours = (int)(decimalMinutes / 60);
            int minutes = (int)(decimalMinutes % 60);
            return $"{hours:D2}:{minutes:D2}";
        }
        public byte[] PrintCustomerSlaTimesSummary(List<SpTimesheet> timeSheet, string startDate, string endDate,int? cuRecNo)
        {
            List<SpClient> clients = this._ctx.SpClients.Where(client => client.CuRecno == cuRecNo).ToList();
                        
            DateTime startDateTime;
            DateTime endDateTime;

            if (!DateTime.TryParse(startDate, out startDateTime))
            {
                throw new ArgumentException("Invalid start date format.");
            }

            if (!DateTime.TryParse(endDate, out endDateTime))
            {
                throw new ArgumentException("Invalid end date format.");
            }
            var filteredTimeSheets = timeSheet.Where(ts => ts.TsSttime >= startDateTime && ts.TsSttime <= endDateTime).ToList();

            _document = new Document(PageSize.A4, 30f, 90f, 15f, 30f);
            _document.SetPageSize(PageSize.A4.Rotate());
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);

            _document.Open();

            PdfPTable _pdfTableHeading = new PdfPTable(1);
            _pdfTableHeading.WidthPercentage = 100;
            _pdfTableHeading.SetWidths(new float[] { 100f });

            PdfPTable _pdfTableHeadingDetails = new PdfPTable(2);
            _pdfTableHeadingDetails.WidthPercentage = 100;
            _pdfTableHeadingDetails.SetWidths(new float[] { 50f, 50f });


            Font bigFont = FontFactory.GetFont("Verdana", 12f, Font.BOLD, new BaseColor(0, 0, 0));
            Font boldFont = FontFactory.GetFont("Verdana", 8, Font.BOLD, new BaseColor(0, 0, 0));
            Font normalFont = FontFactory.GetFont("Verdana", 8, Font.NORMAL, new BaseColor(0, 0, 0));

            PdfPCell currentSummary = new PdfPCell(new Phrase(("Customer SLA Times - Summary Report"), bigFont));
            currentSummary.HorizontalAlignment = Element.ALIGN_CENTER;
            currentSummary.Border = 0;
            currentSummary.PaddingLeft=40;
            _pdfTableHeading.AddCell(currentSummary);
            _document.Add(_pdfTableHeading);


            foreach (var client in clients)
            {
                Phrase pagePhrase = new Phrase();
                pagePhrase.Add(new Chunk("Customer code", boldFont));
                pagePhrase.Add(new Chunk("      "+client.CuNo ?? " ", normalFont));
                pagePhrase.Add(new Chunk("                    "+client.CuName ?? " ", normalFont));

                PdfPCell CustInfo = new PdfPCell(pagePhrase);
                CustInfo.Border = 0;
                CustInfo.PaddingTop = 10;
                _pdfTableHeadingDetails.AddCell(CustInfo);

                Phrase startPeriod = new Phrase();
                startPeriod.Add(new Chunk("                                                                   " + "Starting Period", boldFont));
                startPeriod.Add(new Chunk("      "+startDateTime.ToString("MMM  yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), normalFont));

                PdfPCell period = new PdfPCell(startPeriod);
                period.Border = 0;
                period.PaddingTop = 10;
                _pdfTableHeadingDetails.AddCell(period);


                Phrase dateRange = new Phrase();
                dateRange.Add(new Chunk("Date range", boldFont));
                dateRange.Add(new Chunk("              " + startDateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), normalFont));
                dateRange.Add(new Chunk("              " + endDateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), normalFont));

                PdfPCell Date = new PdfPCell(dateRange);
                Date.Border = 0;
                Date.PaddingTop = 5;
                _pdfTableHeadingDetails.AddCell(Date);

                Phrase supportHours = new Phrase();
                supportHours.Add(new Chunk("                                                                   "+"Support hours", boldFont));
                supportHours.Add(new Chunk(" ", normalFont));
                supportHours.Add(new Chunk(" ", normalFont));

                PdfPCell Hours = new PdfPCell(supportHours);
                Hours.Border = 0;
                Hours.PaddingTop = 5;
                _pdfTableHeadingDetails.AddCell(Hours);

                _document.Add(_pdfTableHeadingDetails);
            }

            PdfPTable _pdfTableTitle = new PdfPTable(11);
            _pdfTableTitle.WidthPercentage = 100;
            _pdfTableTitle.SetWidths(new float[] { 7.5f, 7.5f, 7.5f, 7.5f, 7.5f, 10f, 20f, 5f, 10f, 15f, 10f });
            Font font1 = FontFactory.GetFont("verdena", 8f, Font.BOLD, new BaseColor(0, 0, 0));

            PdfPCell clientCode = new PdfPCell(new Phrase("Client \nCode", font1));
            //clientCode.Border = 0;
            //clientCode.PaddingTop = 10;
            _pdfTableTitle.AddCell(clientCode);

            PdfPCell srNo = new PdfPCell(new Phrase("SR no", font1));
            //srNo.Border = 0;
            //srNo.PaddingTop = 10;
            _pdfTableTitle.AddCell(srNo);

            PdfPCell modNo = new PdfPCell(new Phrase("Mod No", font1));
            //modNo.Border = 0;
            //modNo.PaddingTop = 10;
            _pdfTableTitle.AddCell(modNo);

            PdfPCell categoryProg = new PdfPCell(new Phrase("Category\n/Program", font1));
            //categoryProg.Border = 0;
            //categoryProg.PaddingTop = 10;
            _pdfTableTitle.AddCell(categoryProg);

            PdfPCell type = new PdfPCell(new Phrase("Type", font1));
            //type.Border = 0;
            //type.PaddingTop = 10;
            _pdfTableTitle.AddCell(type);

            PdfPCell timesheetDate = new PdfPCell(new Phrase("Timesheet date", font1));
            //timesheetDate.Border = 0;
            //timesheetDate.PaddingTop = 10;
            _pdfTableTitle.AddCell(timesheetDate);

            PdfPCell description = new PdfPCell(new Phrase("Description", font1));
            //description.Border = 0;
            //description.PaddingTop = 10;
            _pdfTableTitle.AddCell(description);

            PdfPCell softwareUpdate = new PdfPCell(new Phrase("Software update", font1));
            //softwareUpdate.Border = 0;
            //softwareUpdate.PaddingTop = 10;
            _pdfTableTitle.AddCell(softwareUpdate);

            PdfPCell generalSupport = new PdfPCell(new Phrase("General support", font1));
            //generalSupport.Border = 0;
            //generalSupport.PaddingTop = 10;
            //generalSupport.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            _pdfTableTitle.AddCell(generalSupport);

            PdfPCell quoteApporvedWork = new PdfPCell(new Phrase("Quote Approved Work", font1));
            //quoteApporvedWork.Border = 0;
            //quoteApporvedWork.PaddingTop = 10;
            //quoteApporvedWork.PaddingLeft = 10;
            _pdfTableTitle.AddCell(quoteApporvedWork);

            PdfPCell total = new PdfPCell(new Phrase("Total", font1));
            //total.Border = 0;
            //total.PaddingTop = 10;
            //total.PaddingLeft = 10;
            _pdfTableTitle.AddCell(total);

            _document.Add(_pdfTableTitle);

            foreach (var timeSheetFilterDate in timeSheet)
            {
                header(timeSheetFilterDate);
            }
            _document.Close();
            return _memoryStream.ToArray();
        }

        private void header(SpTimesheet timeSheet)
        {
            PdfPTable _pdfTableHeading = new PdfPTable(1);
            _pdfTableHeading.TotalWidth = 150;
            _pdfTableHeading.HorizontalAlignment = Element.ALIGN_CENTER;

            Font bigFont = FontFactory.GetFont("Verdana", 12f, Font.BOLD, new BaseColor(0, 0, 0));
            Font boldFont = FontFactory.GetFont("CIDFont", 8, Font.BOLD, new BaseColor(0, 0, 0));
            Font normalFont = FontFactory.GetFont("CIDFont", 8, Font.NORMAL, new BaseColor(0, 0, 0));

            PdfPCell currentSummary = new PdfPCell(new Phrase((" "), bigFont));
            currentSummary.Border = 0;
            _pdfTableHeading.AddCell(currentSummary);
            _document.Add(_pdfTableHeading);
        }
    }
   
}