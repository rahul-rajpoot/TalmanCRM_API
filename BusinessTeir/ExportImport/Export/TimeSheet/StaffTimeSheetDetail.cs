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
        public string ConvertDecimalMinutesToTimeFormat(double decimalMinutes)
        {
            int hours = (int)(decimalMinutes / 60);
            int minutes = (int)(decimalMinutes % 60);
            return $"{hours:D2}:{minutes:D2}";
        }
        public decimal ConvertTimeStringToDecimalMinutes(string timeString)
        {
            try
            {
                string[] timeParts = timeString.Split(':');

                if (timeParts.Length != 2)
                {
                    throw new FormatException("Invalid time format. Expected format is hh:mm.");
                }

                int hours = int.Parse(timeParts[0]);
                int minutes = int.Parse(timeParts[1]);

                if (hours < 0 || hours >= 24 || minutes < 0 || minutes >= 60)
                {
                    throw new ArgumentOutOfRangeException("Hours should be between 0 and 23 and minutes between 0 and 59.");
                }

                decimal totalMinutes = hours * 60 + minutes;
                return totalMinutes;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return -1; // or another value indicating error
            }
        }
        public string DecimalMinutesToTime(decimal decimalMinutes)
        {
            // Extract hours and minutes
            int totalMinutes = (int)Math.Round(decimalMinutes);
            int hours = totalMinutes / 60;
            int minutes = totalMinutes % 60;

            // Format hours and minutes to ensure two digits
            string timeStr = $"{hours:D2}:{minutes:D2}";

            return timeStr;
        }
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
            _document = new Document(PageSize.A4, 2f, 30f, 20f, 30f);
            _document.SetPageSize(PageSize.A4.Rotate());
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);
            _document.Open();

            var footer = new StaffTimeSheetDetailsFooterPage();
            footer.StartDateTime = startDateTime;
            footer.EndDateTime = endDateTime;
            writer.PageEvent = footer;  

            #endregion
            foreach (SpStaff staff in staffList)
            {
                if (staffList.IndexOf(staff) > 0)
                {
                    _document.NewPage(); // Add a new page for each staff starting from the second one
                }

                List<SpTimesheet> filterList = new List<SpTimesheet>();
                List<SpTimesheet> filterList1 = new List<SpTimesheet>();

                filterList = timeSheets
                .Where(x => x.TsSttime.Date >= startDateTime && x.TsSttime.Date <= endDateTime && x.TsSfrecno.Equals(staff.SfRecno))
                .GroupBy(x => x.TsSttime.Date)  
                .Select(g => g.OrderBy(x => x.TsSttime.Date).First())  
                .OrderBy(x => x.TsSttime.Date)  
                .ToList();
                if (filterList.Count >= 0)
                {
                    foreach (SpTimesheet timesheet in filterList)
                    {
                        TimeSpan totalTime = TimeSpan.Zero;

                        PdfPTable _pdfTableStaff = new PdfPTable(2);
                        _pdfTableStaff.WidthPercentage = 100;
                        _pdfTableStaff.SetWidths(new float[] { 20f, 80f });

                        Font boldFont = FontFactory.GetFont("verdena", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));
                        Font normalFont = FontFactory.GetFont("verdena", 8.5f, Font.NORMAL, new BaseColor(0, 0, 0));
                        Font bigFont = FontFactory.GetFont("CIDFont", 10.5f, Font.BOLD, new BaseColor(0, 0, 0));

                        Phrase dateRangeFrom = new Phrase();
                        dateRangeFrom.Add(new Chunk("Date   ", boldFont));
                        dateRangeFrom.Add(new Chunk(timesheet.TsSttime.ToString(" dddd, dd MMM yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), normalFont));
                        PdfPCell cellDate = new PdfPCell(dateRangeFrom);
                        cellDate.Border = 0;
                        cellDate.PaddingTop = 10;
                        _pdfTableStaff.AddCell(cellDate);

                        Phrase staffPhrase = new Phrase();
                        staffPhrase.Add(new Chunk("Staff   ", boldFont));
                        staffPhrase.Add(new Chunk(staff.SfNo.Trim() + "   (" + staff.SfName.Trim() + ")", normalFont));
                        PdfPCell cellStaff = new PdfPCell(staffPhrase);
                        cellStaff.Border = 0;
                        cellStaff.PaddingTop = 10;
                        _pdfTableStaff.AddCell(cellStaff);

                        _document.Add(_pdfTableStaff);

                        PdfContentByte cb = writer.DirectContent;
                        float yPos = cb.PdfDocument.GetVerticalPosition(true);
                        cb.SetLineWidth(0.5f);
                        cb.MoveTo(_document.LeftMargin, yPos - 5);
                        cb.LineTo(_document.PageSize.Width - _document.RightMargin, yPos - 5);
                        cb.Stroke();

                        PdfPTable _pdfTableHeader = new PdfPTable(10);
                        _pdfTableHeader.WidthPercentage = 100;
                        _pdfTableHeader.SetWidths(new float[] { 7f, 28f, 5f, 7f, 7f, 7f, 5f, 5f, 5f, 24f });
                        Font font1 = FontFactory.GetFont("verdena", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));

                        PdfPCell cellSrNo = new PdfPCell(new Phrase("SR No", font1));
                        cellSrNo.Border = 0;
                        cellSrNo.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellSrNo);

                        PdfPCell cellSrDescription = new PdfPCell(new Phrase("SR Description", font1));
                        cellSrDescription.Border = 0;
                        cellSrDescription.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellSrDescription);

                        PdfPCell cellType = new PdfPCell(new Phrase("Type", font1));
                        cellType.Border = 0;
                        cellType.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellType);

                        PdfPCell cellModNo = new PdfPCell(new Phrase("Mod No", font1));
                        cellModNo.Border = 0;
                        cellModNo.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellModNo);

                        PdfPCell cellProgram = new PdfPCell(new Phrase("Program", font1));
                        cellProgram.Border = 0;
                        cellProgram.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellProgram);

                        PdfPCell cellClient = new PdfPCell(new Phrase("Client", font1));
                        cellClient.Border = 0;
                        cellClient.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellClient);

                        PdfPCell cellStart = new PdfPCell(new Phrase("Start", font1));
                        cellStart.Border = 0;
                        cellStart.PaddingTop = 10;
                        cellStart.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                        _pdfTableHeader.AddCell(cellStart);

                        PdfPCell cellEnd = new PdfPCell(new Phrase("End", font1));
                        cellEnd.Border = 0;
                        cellEnd.PaddingTop = 10;
                        cellEnd.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                        _pdfTableHeader.AddCell(cellEnd);

                        PdfPCell cellTime = new PdfPCell(new Phrase("Time", font1));
                        cellTime.Border = 0;
                        cellTime.PaddingTop = 10;
                        cellTime.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                        _pdfTableHeader.AddCell(cellTime);

                        PdfPCell cellDescription = new PdfPCell(new Phrase("Description", font1));
                        cellDescription.Border = 0;
                        cellDescription.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellDescription);

                        _document.Add(_pdfTableHeader);

                        double totalMinutesSum = 0;

                        filterList1 = timeSheets.Where(x => x.TsSttime.Date.Equals(timesheet.TsSttime.Date) && x.TsSfrecno.Equals(staff.SfRecno)).ToList();
                        foreach (SpTimesheet spTimesheet in filterList1)
                        {
                            totalMinutesSum += (double)spTimesheet.TsMinutes;

                            PdfPTable _pdfTableHeaderValue = new PdfPTable(10);
                            _pdfTableHeaderValue.WidthPercentage = 100;
                            _pdfTableHeaderValue.SetWidths(new float[] { 7f, 28f, 5f, 7f, 7f, 7f, 5f, 5f, 5f, 24f });
                            Font NormalFont = FontFactory.GetFont("verdena", 8.5f, Font.NORMAL, new BaseColor(0, 0, 0));
                            Font fontRed = FontFactory.GetFont("verdena", 8.5f, Font.NORMAL, new BaseColor(255, 0, 0));

                            SpSupportRequest request = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno.Equals(spTimesheet.TsSrrecno));
                            SpModification modification = this._ctx.SpModifications.FirstOrDefault(x => x.MoRecno.Equals(spTimesheet.TsMorecno));

                            if (modification != null)
                            {
                                SpSoftwareMaster softwareMaster = this._ctx.SpSoftwareMasters.FirstOrDefault(x => x.SmRecno.Equals(modification.MoSmrecno));
                                if (softwareMaster != null)
                                {
                                    modification.program = softwareMaster.SmInname;
                                }
                            }
                            SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(request.SrCurecno));


                            spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                            decimal totalMinutes = this.ConvertTimeStringToDecimalMinutes(spTimesheet.StartTime) + spTimesheet.TsMinutes;
                            spTimesheet.EndTime = this.DecimalMinutesToTime(totalMinutes);

                            PdfPCell SrNo = new PdfPCell(new Phrase(request.SrNo?.ToString().Trim() ?? " ", NormalFont));
                            SrNo.Border = 0;
                            SrNo.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                            SrNo.MinimumHeight = 15;
                            //SrNo.PaddingTop = 10;
                            _pdfTableHeaderValue.AddCell(SrNo);

                            PdfPCell SrDescription = new PdfPCell(new Phrase(request.SrGendesc ?? " ", NormalFont));
                            SrDescription.Border = 0;
                            SrDescription.MinimumHeight = 15;
                            //SrDescription.PaddingTop =10 ;
                            _pdfTableHeaderValue.AddCell(SrDescription);

                            string chargable = "";
                            string bug = "";

                            if (spTimesheet.TsChgeF == true)
                            {
                                chargable = "C";
                            }
                            else
                            {
                                chargable = " ";
                            }

                            if (request.SrBugfix == "Y")
                            {
                                bug = "        B";
                            }
                            else
                            {
                                bug = " ";
                            }

                            Phrase pagePhrase = new Phrase();

                            Chunk chargableChunk = new Chunk(chargable, fontRed);
                            pagePhrase.Add(chargableChunk);

                            Chunk bugChunk = new Chunk(bug, normalFont);
                            pagePhrase.Add(bugChunk);

                            // Create a new PdfPCell and add the phrase
                            PdfPCell Type = new PdfPCell(pagePhrase);
                            Type.HorizontalAlignment = Element.ALIGN_LEFT;
                            //Type.PaddingTop = 3;
                            //Type.MinimumHeight = 15;
                            Type.Border = 0;
                            _pdfTableHeaderValue.AddCell(Type);


                            PdfPCell ModNo = new PdfPCell(new Phrase(spTimesheet.TsMorecno == 0 ? " " : spTimesheet.TsMorecno.ToString(), NormalFont));
                            ModNo.MinimumHeight = 15;
                            //ModNo.PaddingTop = 10;
                            ModNo.Border = 0;
                            _pdfTableHeaderValue.AddCell(ModNo);

                            if (modification != null)
                            {
                                PdfPCell Program = new PdfPCell(new Phrase(modification.program ?? " ", NormalFont));
                                Program.Border = 0;
                                Program.MinimumHeight = 15;
                                //Program.PaddingTop = 10;
                                _pdfTableHeaderValue.AddCell(Program);
                            }
                            else
                            {
                                PdfPCell Program = new PdfPCell(new Phrase(" ", NormalFont));
                                Program.Border = 0;
                                Program.MinimumHeight = 15;
                                //Program.PaddingTop = 10;
                                _pdfTableHeaderValue.AddCell(Program);
                            }

                            PdfPCell Client = new PdfPCell(new Phrase(client.CuNo ?? " ", NormalFont));
                            Client.Border = 0;
                            Client.MinimumHeight = 15;
                            //Client.PaddingTop = 10;
                            _pdfTableHeaderValue.AddCell(Client);

                            PdfPCell Start = new PdfPCell(new Phrase(spTimesheet.StartTime ?? " ", NormalFont));
                            Start.Border = 0;
                            Start.MinimumHeight = 15;
                            Start.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                            // Start.PaddingTop = 10;
                            _pdfTableHeaderValue.AddCell(Start);

                            PdfPCell End = new PdfPCell(new Phrase(spTimesheet.EndTime ?? " ", NormalFont));
                            End.Border = 0;
                            End.MinimumHeight = 15;
                            //End.PaddingTop = 10;
                            End.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                            _pdfTableHeaderValue.AddCell(End);

                            string Timee = ConvertDecimalMinutesToTimeFormat((double)spTimesheet.TsMinutes);
                            PdfPCell Time = new PdfPCell(new Phrase(Timee, NormalFont));
                            Time.Border = 0;
                            Time.MinimumHeight = 15;
                            Time.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                            //Time.PaddingTop = 10;
                            _pdfTableHeaderValue.AddCell(Time);

                            if (spTimesheet != null)
                            {
                                PdfPCell Description = new PdfPCell(new Phrase(spTimesheet.TsGendesc ?? " ", NormalFont));
                                Description.Border = 0;
                                Description.MinimumHeight = 15;
                                //Description.PaddingTop = 10;
                                _pdfTableHeaderValue.AddCell(Description);
                            }
                            else
                            {
                                PdfPCell Description = new PdfPCell(new Phrase(" ", NormalFont));
                                Description.Border = 0;
                                Description.MinimumHeight = 15;
                                //Description.PaddingTop = 10;
                                _pdfTableHeaderValue.AddCell(Description);
                            }

                            _document.Add(_pdfTableHeaderValue);
                        }

                        PdfContentByte cb1 = writer.DirectContent;
                        float yPos1 = cb.PdfDocument.GetVerticalPosition(true);
                        cb.SetLineWidth(0.5f);
                        cb.MoveTo(_document.LeftMargin, yPos1 - 0);
                        cb.LineTo(_document.PageSize.Width - _document.RightMargin, yPos1 - 0);
                        cb.Stroke();

                        PdfPTable finalTable = new PdfPTable(10);
                        finalTable.WidthPercentage = 100;
                        finalTable.SetWidths(new float[] { 7f, 28f, 5f, 7f, 7f, 7f, 5f, 5f, 5f, 24f });
                        Font finalFont = FontFactory.GetFont("verdena", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));

                        for (int i = 0; i < 8; i++)
                        {
                            PdfPCell emptyCell = new PdfPCell(new Phrase(" ", finalFont)); // You can add " " or any other placeholder text
                            emptyCell.Border = PdfPCell.NO_BORDER;
                            finalTable.AddCell(emptyCell);
                        }

                        string totalFormattedTime = ConvertDecimalMinutesToTimeFormat(totalMinutesSum);

                        // Add the total time to the final cell
                        PdfPCell TimeTotal = new PdfPCell(new Phrase(totalFormattedTime, finalFont));
                        TimeTotal.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                        TimeTotal.Border = PdfPCell.NO_BORDER;
                        TimeTotal.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                        TimeTotal.PaddingBottom = 10;
                        finalTable.AddCell(TimeTotal);

                        PdfPCell blank = new PdfPCell(new Phrase(" ", finalFont));
                        blank.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        blank.Border = PdfPCell.NO_BORDER;
                        blank.PaddingLeft = 10;
                        finalTable.AddCell(blank);
                        _document.Add(finalTable);
                    }
                }
                if(filterList.Count == 0) {

                    PdfPTable Table = new PdfPTable(1);
                    Table.WidthPercentage = 100;
                    Table.SetWidths(new float[] { 100f });
                    Font bigFont = FontFactory.GetFont("CIDFont", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));

                    PdfPCell cell = new PdfPCell(new Phrase(("No Record found for Staff: (" + staff.SfName.Trim() + ") in the given Date Range."), bigFont));
                    cell.Border = 0;
                    cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                    Table.AddCell(cell);
                    _document.Add(Table);
                }
            }
            _document.Close();
            return _memoryStream.ToArray();
        }
    }
    public partial class StaffTimeSheetDetailsFooterPage : PdfPageEventHelper
    {
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string CurrentStaffName { get; set; }
        public string CurrentDate { get; set; }
        public override void OnEndPage(PdfWriter writer, Document _document)
        {
            base.OnEndPage(writer, _document);

            //PdfContentByte cb = writer.DirectContent;
            //cb.SetLineWidth(0.5f);
            //cb.MoveTo(0f, _document.PageSize.GetTop(38f));
            //cb.LineTo(_document.PageSize.Width - 25f, _document.PageSize.GetTop(38f));
            //cb.Stroke();

            // Staff Timesheets Summary

            PdfPTable _pdfTableSummary = new PdfPTable(1);
            _pdfTableSummary.TotalWidth = 150;
            _pdfTableSummary.HorizontalAlignment = Element.ALIGN_LEFT;

            Font bigFont = FontFactory.GetFont("CIDFont", 10.5f, Font.BOLD, new BaseColor(0, 0, 0));
            Font boldFont = FontFactory.GetFont("CIDFont", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));
            Font normalFont = FontFactory.GetFont("CIDFont", 8.5f, Font.NORMAL, new BaseColor(0, 0, 0));

            PdfPCell currentSummary = new PdfPCell(new Phrase(("Staff Timesheets Detailed"), bigFont));
            currentSummary.Border = 0;
            _pdfTableSummary.AddCell(currentSummary);
            _pdfTableSummary.WriteSelectedRows(0, -1, 10, _document.PageSize.Height - 2, writer.DirectContent);

            // Date Range
            PdfPTable _pdfTableDateRange = new PdfPTable(1);
            _pdfTableDateRange.TotalWidth = 150;
            _pdfTableDateRange.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell cellDateRange = new PdfPCell(new Phrase(("Date Range"), boldFont));
            cellDateRange.Border = 0;
            _pdfTableDateRange.AddCell(cellDateRange);
            _pdfTableDateRange.WriteSelectedRows(-10, 10, 200, _document.PageSize.Height - 2, writer.DirectContent);

            // StartDateTime
            PdfPTable _pdfTableFromDate = new PdfPTable(1);
            _pdfTableFromDate.TotalWidth = 150;
            _pdfTableFromDate.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell cellDateFrom = new PdfPCell(new Phrase(StartDateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), normalFont));
            cellDateFrom.Border = 0;
            _pdfTableFromDate.AddCell(cellDateFrom);
            _pdfTableFromDate.WriteSelectedRows(-10, 10, 250, _document.PageSize.Height - 2, writer.DirectContent);

            // EndDateTime
            PdfPTable _pdfTableEndDate = new PdfPTable(1);
            _pdfTableEndDate.TotalWidth = 150;
            _pdfTableEndDate.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell cellDateEnd = new PdfPCell(new Phrase(EndDateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), normalFont));
            cellDateEnd.Border = 0;
            _pdfTableEndDate.AddCell(cellDateEnd);
            _pdfTableEndDate.WriteSelectedRows(-10, 10, 320, _document.PageSize.Height - 2, writer.DirectContent);

            // Page number
            PdfPTable _pdfTablePageNoDate = new PdfPTable(1);
            _pdfTablePageNoDate.WidthPercentage = 100;
            _pdfTablePageNoDate.TotalWidth = 450;
            _pdfTablePageNoDate.SetWidths(new float[] { 100 });

            int pageCount = writer.PageNumber;
            Phrase pagePhrase = new Phrase();
            pagePhrase.Add(new Chunk("Page     ", boldFont)); // Bold "Page"
            pagePhrase.Add(new Chunk(pageCount.ToString(), normalFont)); // Normal page number

            PdfPCell pageNo = new PdfPCell(pagePhrase);
            pageNo.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            pageNo.Border = 0;
            _pdfTablePageNoDate.AddCell(pageNo);

            _pdfTablePageNoDate.WriteSelectedRows(0, -1, 360, 13, writer.DirectContent);

            //Printed Date and Time Now

            PdfPTable _pdfTableDateTime = new PdfPTable(1);
            _pdfTableDateTime.TotalWidth = 150;
            _pdfTableDateTime.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPTable _pdfTablePrinted = new PdfPTable(1);
            _pdfTablePrinted.TotalWidth = 105;
            _pdfTablePrinted.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell printed = new PdfPCell(new Phrase("SPTS4002  V9.40  Printed", normalFont));
            printed.Border = 0;
            _pdfTablePrinted.AddCell(printed);
            _pdfTablePrinted.WriteSelectedRows(0, -1, 0, 13, writer.DirectContent);

            PdfPCell currentDateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yy  hh:mm:ss"), normalFont));
            currentDateCell.Border = 0;
            _pdfTableDateTime.AddCell(currentDateCell);

            _pdfTableDateTime.WriteSelectedRows(0, -1, 110, 13, writer.DirectContent);
        }
    }   
}
