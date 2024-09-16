using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using static NPOI.HSSF.Util.HSSFColor;

namespace BusinessTeir.ExportImport.Export.TimeSheet
{
    public class StaffTimeSheetSummary : PdfPageEventHelper
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;
        public StaffTimeSheetSummary(BusinessContext btx, localdbContext ctx, SignedInUserPrivilege signedInUserPrivilege)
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
        public byte[] PrintStaffTimeSheetSummary(List<SpTimesheet> timeSheets, string startDate, string endDate, List<SpStaff> staffList, string SrWithFilter)
        {
           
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
            var filteredTimeSheets = timeSheets.Where(ts => ts.TsSttime >= startDateTime && ts.TsSttime <= endDateTime).ToList();

            _document = new Document(PageSize.A4, 4f, 30f, 20f, 30f);
            _document.SetPageSize(PageSize.A4.Rotate());
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);

            _document.Open();

            var footer = new StaffTimeSheetSummaryFooterPage();
            footer.StartDateTime = startDateTime;
            footer.EndDateTime = endDateTime;
            writer.PageEvent = footer;

            foreach (var staff in staffList)
            {
                List<SpTimesheet> staffTimeSheets = filteredTimeSheets.Where(ts => ts.TsSfrecno == staff.SfRecno).GroupBy(ts => new { ts.TsMorecno, ts.TsSrrecno }).Select(g => new SpTimesheet
                {
                    TsRecno = g.First().TsRecno,
                    TsSfrecno = g.First().TsSfrecno,
                    TsMorecno = g.Key.TsMorecno,
                    TsSrrecno = g.Key.TsSrrecno,
                    TsCategry = g.First().TsCategry,
                    TsSttime = g.First().TsSttime,
                    TsMinutes = g.First().TsMinutes,
                    TsChgeF = g.First().TsChgeF,
                    TsComplet = g.First().TsComplet,
                    TsNotes = g.First().TsNotes,
                    TsChgdate = g.First().TsChgdate,
                    TsInrecno = g.First().TsInrecno,
                    TsItemid = g.First().TsItemid,
                    TsUplogin = g.First().TsUplogin,
                    TsUpsfrn = g.First().TsUpsfrn,
                    TsCrsfrn = g.First().TsCrsfrn,
                    TsUpdate = g.First().TsUpdate,
                    TsCrdate = g.First().TsCrdate,
                    TsCrlogin = g.First().TsCrlogin,
                    TsGendesc = g.First().TsGendesc,
                    TsSource = g.First().TsSource,
                    CommDirection = g.First().CommDirection,
                    TsCuCtrecno = g.First().TsCuCtrecno,
                    TsInternalOnly = g.First().TsInternalOnly,
                    count = g.Count()
                }).ToList();

                if (staffTimeSheets.Count >= 0)
                {
                    int totalMinutes = (int)staffTimeSheets.Sum(ts => ts.TsMinutes);

                    // Loop through the timesheets in batches to fit them onto a page
                    int itemsPerPage = 34;
                    for (int i = 0; i < staffTimeSheets.Count; i += itemsPerPage)
                    {
                        if (i > 0) _document.NewPage();

                        PdfPTable _pdfTableStaff = new PdfPTable(1);
                        _pdfTableStaff.WidthPercentage = 100;
                        _pdfTableStaff.SetWidths(new float[] { 100 });

                        Font boldFont = FontFactory.GetFont("verdena", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));
                        Font normalFont = FontFactory.GetFont("verdena", 8.5f, Font.NORMAL, new BaseColor(0, 0, 0));
                        Phrase staffPhrase = new Phrase();
                        staffPhrase.Add(new Chunk("Staff   ", boldFont));
                        staffPhrase.Add(new Chunk(staff.SfNo.Trim() + "   (" + staff.SfName.Trim() + ")", normalFont));

                        PdfPCell cellStaff = new PdfPCell(staffPhrase);
                        cellStaff.Border = 0;
                        _pdfTableStaff.AddCell(cellStaff);
                        _document.Add(_pdfTableStaff);

                        // Add the Title to the document
                        PdfPTable _pdfTableHeader = new PdfPTable(9);
                        _pdfTableHeader.WidthPercentage = 100;
                        _pdfTableHeader.SetWidths(new float[] { 9f, 33f, 5f, 7f, 33f, 8f, 5f, 5f, 10f });
                        Font font1 = FontFactory.GetFont("verdena", 8f, Font.BOLD, new BaseColor(0, 0, 0));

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

                        PdfPCell cellDescription = new PdfPCell(new Phrase("Mod Description", font1));
                        cellDescription.Border = 0;
                        cellDescription.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellDescription);

                        PdfPCell cellProgram = new PdfPCell(new Phrase("Program", font1));
                        cellProgram.Border = 0;
                        cellProgram.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellProgram);

                        PdfPCell cellClient = new PdfPCell(new Phrase("Client", font1));
                        cellClient.Border = 0;
                        cellClient.PaddingTop = 10;
                        _pdfTableHeader.AddCell(cellClient);

                        PdfPCell cellCnt = new PdfPCell(new Phrase("Cnt", font1));
                        cellCnt.Border = 0;
                        cellCnt.PaddingTop = 10;
                        cellCnt.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                        _pdfTableHeader.AddCell(cellCnt);

                        PdfPCell cellTime = new PdfPCell(new Phrase("Time", font1));
                        cellTime.Border = 0;
                        cellTime.PaddingTop = 10;
                        cellTime.PaddingLeft = 10;
                        _pdfTableHeader.AddCell(cellTime);
                        _document.Add(_pdfTableHeader);

                        var timeSheetBatch = staffTimeSheets.Skip(i).Take(itemsPerPage);

                        foreach (var timeSheet in timeSheetBatch)
                        {
                            header(timeSheet);
                        }
                    }
                    if (staffTimeSheets.Count == 0)
                    {
                        PdfContentByte cb = writer.DirectContent;
                        float yPos = cb.PdfDocument.GetVerticalPosition(true);
                        cb.SetLineWidth(0.5f);
                        cb.MoveTo(_document.LeftMargin, yPos - 0);
                        cb.LineTo(_document.PageSize.Width - _document.RightMargin, yPos - 0);
                        cb.Stroke();

                        PdfPTable Table = new PdfPTable(1);
                        Table.WidthPercentage = 100;
                        Table.SetWidths(new float[] { 100f });
                        Font Font = FontFactory.GetFont("verdena", 8f, Font.BOLD, new BaseColor(0, 0, 0));

                        PdfPCell cell = new PdfPCell(new Phrase("No Record found for Staff: ("+staff.SfName.Trim() + ") in the given Date Range.", Font));
                        cell.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                        cell.Border = PdfPCell.NO_BORDER;
                        Table.AddCell(cell);
                        _document.Add(Table);
                    }

                    PdfPTable finalTable = new PdfPTable(9);
                    finalTable.WidthPercentage = 100;
                    finalTable.SetWidths(new float[] { 10f, 33f, 4f, 7f, 33f, 8f, 5f, 5f, 10f });
                    Font finalFont = FontFactory.GetFont("verdena", 8f, Font.BOLD, new BaseColor(0, 0, 0));

                    for (int i = 0; i < 7; i++)
                    {
                        PdfPCell emptyCell = new PdfPCell(new Phrase(" ", finalFont)); // You can add " " or any other placeholder text
                        emptyCell.Border = PdfPCell.NO_BORDER;
                        finalTable.AddCell(emptyCell);
                    }
                    if (staffTimeSheets.Count==0)
                    {
                        PdfPCell CntTotal = new PdfPCell(new Phrase(" ", finalFont));
                        CntTotal.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                        CntTotal.Border = PdfPCell.NO_BORDER;
                        finalTable.AddCell(CntTotal);
                    }
                    else
                    {
                        var count = staffTimeSheets.Count;
                        PdfPCell CntTotal = new PdfPCell(new Phrase(count.ToString(), finalFont));
                        CntTotal.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                        CntTotal.Border = PdfPCell.NO_BORDER;
                        finalTable.AddCell(CntTotal);
                    }
                    if (staffTimeSheets.Count == 0)
                    {
                        PdfPCell timeTotal = new PdfPCell(new Phrase(" ", finalFont));
                        timeTotal.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        timeTotal.Border = PdfPCell.NO_BORDER;
                        timeTotal.PaddingLeft = 10;
                        finalTable.AddCell(timeTotal);
                        _document.Add(finalTable);
                    }
                    else
                    {
                        string totalFormattedTime = ConvertDecimalMinutesToTimeFormat(totalMinutes);
                        PdfPCell timeTotal = new PdfPCell(new Phrase(totalFormattedTime, finalFont));
                        timeTotal.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        timeTotal.Border = PdfPCell.NO_BORDER;
                        timeTotal.PaddingLeft = 10;
                        finalTable.AddCell(timeTotal);
                        _document.Add(finalTable);
                    }
                    

                    _document.NewPage();
                }
            }
            _document.Close();
            return _memoryStream.ToArray();
        }
        private void header(SpTimesheet timeSheet)
        {
            //SpMajorRelease spMajorRelease = new SpMajorRelease();
            SpSupportRequest request = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno.Equals(timeSheet.TsSrrecno));
            SpModification modification = this._ctx.SpModifications.FirstOrDefault(x => x.MoRecno.Equals(timeSheet.TsMorecno));

            if (modification != null)
            {
                SpSoftwareMaster softwareMaster = this._ctx.SpSoftwareMasters.FirstOrDefault(x => x.SmRecno.Equals(modification.MoSmrecno));
                if (softwareMaster != null)
                {
                    modification.program = softwareMaster.SmInname;
                }
            }
            SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(request.SrCurecno));

            PdfPTable _pdfTableHeader = new PdfPTable(9);
            _pdfTableHeader.WidthPercentage = 100;
            _pdfTableHeader.SetWidths(new float[] { 9f, 33f, 5f, 7f, 33f, 8f, 5f, 5f, 10f });
            Font font1 = FontFactory.GetFont("verdena", 8f, Font.NORMAL, new BaseColor(0, 0, 0));
            Font fontRed = FontFactory.GetFont("verdena", 8f, Font.NORMAL, new BaseColor(255, 0, 0));

            PdfPCell cellSrNo = new PdfPCell(new Phrase(request.SrNo?.ToString().Trim() ?? " ", font1));
            cellSrNo.Border = 0;
            cellSrNo.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellSrNo.MinimumHeight = 15;
            cellSrNo.PaddingTop = 3;
            _pdfTableHeader.AddCell(cellSrNo);

            PdfPCell cellSrDescription = new PdfPCell(new Phrase(request.SrGendesc ?? " ", font1));
            cellSrDescription.Border = 0;
            cellSrDescription.PaddingTop = 3;
            cellSrDescription.MinimumHeight = 15;
            _pdfTableHeader.AddCell(cellSrDescription);

            string chargable = "";
            string bug = "";

            if (timeSheet.TsChgeF == true)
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

            Chunk bugChunk = new Chunk(bug, font1);
            pagePhrase.Add(bugChunk);

            // Create a new PdfPCell and add the phrase
            PdfPCell cellType = new PdfPCell(pagePhrase);
            cellType.HorizontalAlignment = Element.ALIGN_LEFT;
            cellType.PaddingTop = 3;
            cellType.MinimumHeight = 15;
            cellType.Border = 0; 

            _pdfTableHeader.AddCell(cellType);

            PdfPCell cellModNo = new PdfPCell(new Phrase(timeSheet.TsMorecno == 0 ? "Timesheet:" : timeSheet.TsMorecno.ToString() ?? " ", font1));
            cellModNo.Border = 0;
            cellModNo.MinimumHeight = 15;
            cellModNo.PaddingTop = 3;
            _pdfTableHeader.AddCell(cellModNo);

            PdfPCell cellDescription = new PdfPCell(new Phrase(timeSheet.TsMorecno == 0 ? timeSheet.TsGendesc ?? " " : modification == null ? "" : modification.MoGendesc ?? "", font1));
            cellDescription.Border = 0;
            cellDescription.MinimumHeight = 15;
            cellDescription.PaddingTop = 3;
            _pdfTableHeader.AddCell(cellDescription);


            if (modification != null)
            {
                if (modification.program != null) { 
                PdfPCell cellProgram = new PdfPCell(new Phrase(modification.program, font1));
                cellProgram.Border = 0;
                cellProgram.MinimumHeight = 15;
                cellProgram.PaddingTop = 3;
                _pdfTableHeader.AddCell(cellProgram);
                }
            }
            else
            {
                PdfPCell cellProgram = new PdfPCell(new Phrase(timeSheet.TsSttime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), font1));
                cellProgram.Border = 0;
                cellProgram.MinimumHeight = 15;
                cellProgram.PaddingTop = 3;
                _pdfTableHeader.AddCell(cellProgram);
            }

            PdfPCell cellClient = new PdfPCell(new Phrase(client.CuNo ?? " ", font1));
            cellClient.Border = 0;
            cellClient.MinimumHeight = 15;
            cellClient.PaddingTop = 3;
            _pdfTableHeader.AddCell(cellClient);

            PdfPCell cellCnt = new PdfPCell(new Phrase(timeSheet.count.ToString(), font1));
            cellCnt.Border = 0;
            cellCnt.MinimumHeight = 15;
            cellCnt.PaddingTop = 3;
            cellCnt.HorizontalAlignment = Element.ALIGN_RIGHT;
            _pdfTableHeader.AddCell(cellCnt);

            string formattedTime = ConvertDecimalMinutesToTimeFormat((double)timeSheet.TsMinutes);
            PdfPCell cellTime = new PdfPCell(new Phrase(formattedTime, font1));
            cellTime.Border = 0;
            cellTime.MinimumHeight = 15;
            cellTime.PaddingTop = 3;
            cellTime.PaddingLeft = 10;
            _pdfTableHeader.AddCell(cellTime);

            _document.Add(_pdfTableHeader);
        }
    }
    public partial class StaffTimeSheetSummaryFooterPage : PdfPageEventHelper
    {
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public override void OnEndPage(PdfWriter writer, Document _document)
        {
            base.OnEndPage(writer, _document);

            PdfContentByte cb = writer.DirectContent;
            cb.SetLineWidth(0.5f);
            cb.MoveTo(0f, _document.PageSize.GetTop(38f));
            cb.LineTo(_document.PageSize.Width - 25f, _document.PageSize.GetTop(38f));
            cb.Stroke();

            // Staff Timesheets Summary
            PdfPTable _pdfTableSummary = new PdfPTable(1);
            _pdfTableSummary.TotalWidth = 150;
            _pdfTableSummary.HorizontalAlignment = Element.ALIGN_LEFT;

            Font bigFont = FontFactory.GetFont("CIDFont", 10.5f, Font.BOLD, new BaseColor(0, 0, 0));
            Font boldFont = FontFactory.GetFont("CIDFont", 8, Font.BOLD, new BaseColor(0, 0, 0));
            Font normalFont = FontFactory.GetFont("CIDFont", 8, Font.NORMAL, new BaseColor(0, 0, 0));

            PdfPCell currentSummary = new PdfPCell(new Phrase(("Staff Timesheets Summary"), bigFont));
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
            _pdfTablePrinted.WriteSelectedRows(0, -1, 3, 13, writer.DirectContent);

            PdfPCell currentDateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yy  hh:mm:ss"), normalFont));
            currentDateCell.Border = 0;
            _pdfTableDateTime.AddCell(currentDateCell);

            _pdfTableDateTime.WriteSelectedRows(0, -1, 100, 13, writer.DirectContent);
        }
    }
}