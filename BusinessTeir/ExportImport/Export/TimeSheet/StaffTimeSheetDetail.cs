using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace BusinessTeir.ExportImport.Export.TimeSheet
{
    public class StaffTimeSheetDetail : PdfPageEventHelper
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;
        public StaffTimeSheetDetail(BusinessContext btx, localdbContext ctx, SignedInUserPrivilege signedInUserPrivilege)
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
        public byte[] PrintStaffTimeSheetDetail(List<SpTimesheet> timeSheets, string startDate, string endDate, List<SpStaff> staffList)
        {
            // Convert startDate and endDate strings to DateTime
            DateTime startDateTime;
            DateTime endDateTime;

            // Try to parse the dates
            if (!DateTime.TryParse(startDate, out startDateTime))
            {
                throw new ArgumentException("Invalid start date format.");
            }

            if (!DateTime.TryParse(endDate, out endDateTime))
            {
                throw new ArgumentException("Invalid end date format.");
            }

            TimeSpan dateDifference = endDateTime - startDateTime;
            int totalDays = dateDifference.Days;

            #region

            // Initialize the Document object
            _document = new Document(PageSize.A4, 2f, 30f, 2f, 30f);
            _document.SetPageSize(PageSize.A4.Rotate());
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);
            _document.Open();

            #endregion
            foreach (SpStaff staff in staffList)
            {
                List<SpTimesheet> filterList = new List<SpTimesheet>();
                List<SpTimesheet> filterList1 = new List<SpTimesheet>();

                filterList = timeSheets
                .Where(x => x.TsSttime.Date >= startDateTime && x.TsSttime.Date <= endDateTime && x.TsSfrecno.Equals(staff.SfRecno))
                .GroupBy(x => x.TsSttime.Date)  
                .Select(g => g.OrderBy(x => x.TsSttime.Date).First())  
                .OrderBy(x => x.TsSttime.Date)  
                .ToList();


                foreach (SpTimesheet timesheet in filterList)
                {
                    TimeSpan totalTime = TimeSpan.Zero;

                    PdfPTable _pdfTableHeading = new PdfPTable(3);
                    _pdfTableHeading.WidthPercentage = 100;
                    _pdfTableHeading.SetWidths(new float[] { 30f, 30f, 30f });
                    Font font = FontFactory.GetFont("verdena", 10f, Font.BOLD, new BaseColor(0, 0, 0));
                    Font fontBold = FontFactory.GetFont("verdena", 8f, Font.BOLD, new BaseColor(0, 0, 0));
                    Font fontNormal = FontFactory.GetFont("verdena", 8f, Font.NORMAL, new BaseColor(0, 0, 0));

                    PdfPCell title = new PdfPCell(new Phrase(staff.SfName, font));
                    //title.Border = 0;
                    //title.PaddingBottom = 15;
                    _pdfTableHeading.AddCell(title);

                    PdfPCell dateRangeFrom = new PdfPCell(new Phrase(timesheet.TsSttime.ToString(), fontBold));
                    //dateRangeFrom.Border = 0;
                    //dateRangeFrom.MinimumHeight = 15;
                    _pdfTableHeading.AddCell(dateRangeFrom);

                    PdfPCell dateRangeEnd = new PdfPCell(new Phrase("01/06/2024", fontNormal));
                    //dateRangeEnd.Border = 0;
                    //dateRangeEnd.MinimumHeight = 15;
                    _pdfTableHeading.AddCell(dateRangeEnd);

                    _document.Add(_pdfTableHeading);

                    filterList1 = timeSheets.Where(x => x.TsSttime.Date.Equals(timesheet.TsSttime.Date) && x.TsSfrecno.Equals(staff.SfRecno)).ToList();
                    foreach (SpTimesheet spTimesheet in filterList1)
                    {
                        totalTime += spTimesheet.TsSttime.TimeOfDay;

                        PdfPTable _pdfTableHeader = new PdfPTable(3);
                        _pdfTableHeader.WidthPercentage = 100;
                        _pdfTableHeader.SetWidths(new float[] { 10f, 80f, 10f });
                        Font font1 = FontFactory.GetFont("verdena", 8f, Font.BOLD, new BaseColor(0, 0, 0));

                        SpSupportRequest request = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno.Equals(spTimesheet.TsSrrecno));

                        PdfPCell cellSrNo = new PdfPCell(new Phrase(request.SrNo.ToString() ?? " ", font1));
                        cellSrNo.Border = 0;
                        cellSrNo.MinimumHeight = 15;
                        _pdfTableHeader.AddCell(cellSrNo);

                        PdfPCell cellSrDescription = new PdfPCell(new Phrase(request.SrGendesc ?? " ", font1));
                        cellSrDescription.Border = 0;
                        cellSrDescription.MinimumHeight = 15;
                        _pdfTableHeader.AddCell(cellSrDescription);

                        PdfPCell cellType = new PdfPCell(new Phrase(" ", font1));
                        cellType.Border = 0;
                        cellType.MinimumHeight = 15;
                        _pdfTableHeader.AddCell(cellType);

                        _document.Add(_pdfTableHeader);
                    }

                }
            }
            _document.Close();
            return _memoryStream.ToArray();
        }
    }
}