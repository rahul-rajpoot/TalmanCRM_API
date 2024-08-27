using Business.Facade;
using BusinessTeir.ExportImport.Export.ReleaseManagemnet;
using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel.Charts;
using System.Collections.Generic;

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
        public byte[] PrintStaffTimeSheetSummary(List<SpTimesheet> timeSheets, string startDate, string endDate, int? staffData)
        {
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
            List<SpTimesheet> filterList = timeSheets.Where(x => x.TsSttime >= startDateTime && x.TsSttime <= endDateTime && x.TsSfrecno.Equals(staffData)).ToList();
            
            #region
            _document = new Document(PageSize.A4, 0f, 30f, 30f, 30f);
            _document.SetPageSize(PageSize.A4.Rotate());
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);

            var footer = new StaffTimeSheetSummaryFooterPage();
            footer.StartDateTime = startDateTime;// Pass startDateTime here
            footer.EndDateTime = endDateTime;  // Pass EndDateTime here

            SpStaff staff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(staffData));
            //footer.staffData = staff.SfNo + " ("+ staff.SfName +")";  // Pass staff recno here


            footer.staffNo = staff.SfNo.Trim();  // Pass staff recno here
            footer.staffName = staff.SfName.Trim();  // Pass staff recno here

            writer.PageEvent = footer;
            _document.Open();

            #endregion
            double totalMinutes = 0;
            foreach (SpTimesheet spTimesheet in filterList)
            {
                this.header(spTimesheet);
                totalMinutes += (double)spTimesheet.TsMinutes; // Cast decimal to double
            }
            PdfContentByte cb = writer.DirectContent;
            float yPos = cb.PdfDocument.GetVerticalPosition(true); // Get the current vertical position
            cb.SetLineWidth(0.5f); // Set the line width (thickness)
            cb.MoveTo(_document.LeftMargin, yPos - 0); // Start point (X, Y)
            cb.LineTo(_document.PageSize.Width - _document.RightMargin, yPos - 0); // End point (X, Y)
            cb.Stroke(); // Draw the line


            PdfPTable finalTable = new PdfPTable(9);
            finalTable.WidthPercentage = 100;
            finalTable.SetWidths(new float[] { 9f, 33f, 5f, 10f, 33f, 10f, 5f, 5f, 5f });

            // Define the font for the final cells
            Font finalFont = FontFactory.GetFont("verdena", 8f, Font.BOLD, new BaseColor(0, 0, 0));

            // Create empty cells for the first 7 columns
            for (int i = 0; i < 7; i++)
            {
                PdfPCell emptyCell = new PdfPCell(new Phrase(" ", finalFont)); // You can add " " or any other placeholder text
                emptyCell.Border = PdfPCell.NO_BORDER;
                finalTable.AddCell(emptyCell);
            }

            // Add the content for the 8th cell (CntTotal)
            PdfPCell CntTotal = new PdfPCell(new Phrase(" ", finalFont));
            CntTotal.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            CntTotal.Border = PdfPCell.NO_BORDER;
            finalTable.AddCell(CntTotal);

            // Convert total minutes to HH:mm format
            string totalFormattedTime = ConvertDecimalMinutesToTimeFormat(totalMinutes);

            // Add the content for the 9th cell (timeTotal)
            PdfPCell timeTotal = new PdfPCell(new Phrase(totalFormattedTime, finalFont));
            timeTotal.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            timeTotal.Border = PdfPCell.NO_BORDER;
            finalTable.AddCell(timeTotal);

            // Add the table to the document
            _document.Add(finalTable);


            _document.Close();
            return _memoryStream.ToArray();
        }
        public string ConvertDecimalMinutesToTimeFormat(double decimalMinutes)
        {
            int hours = (int)(decimalMinutes / 60);
            int minutes = (int)(decimalMinutes % 60);
            return $"{hours:D2}:{minutes:D2}";
        }
        private void header(SpTimesheet timeSheet)
        {
            SpSupportRequest request = this._ctx.SpSupportRequests.FirstOrDefault(x=>x.SrRecno.Equals(timeSheet.TsSrrecno));
            SpModification modification = this._ctx.SpModifications.FirstOrDefault(x => x.MoRecno.Equals(timeSheet.TsMorecno));
            SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(request.SrCurecno));

            PdfPTable _pdfTableHeader = new PdfPTable(9);
            _pdfTableHeader.WidthPercentage = 100;
            _pdfTableHeader.SetWidths(new float[] { 9f, 33f, 5f, 10f, 33f, 10f, 5f, 5f, 5f });
            Font font1 = FontFactory.GetFont("verdena", 8f, Font.NORMAL, new BaseColor(0, 0, 0));

            PdfPCell cellSrNo = new PdfPCell(new Phrase(request.SrNo.ToString() ?? " ", font1));        
            cellSrNo.Border = 0;
            cellSrNo.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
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

            if (modification != null)
            {
                PdfPCell cellModNo = new PdfPCell(new Phrase(modification.MoNo.ToString() ?? " ", font1));
                cellModNo.Border = 0;
                cellModNo.MinimumHeight = 15;
                _pdfTableHeader.AddCell(cellModNo);
            }
            else {
                PdfPCell cellModNo = new PdfPCell(new Phrase(" ", font1));
                cellModNo.Border = 0;
                cellModNo.MinimumHeight = 15;
                _pdfTableHeader.AddCell(cellModNo);
            }

            if (modification != null)
            {
                PdfPCell cellDescription = new PdfPCell(new Phrase(modification.MoGendesc ?? " ", font1));
                cellDescription.Border = 0;
                cellDescription.MinimumHeight = 15;
                _pdfTableHeader.AddCell(cellDescription);
            }
            else
            {
                PdfPCell cellDescription = new PdfPCell(new Phrase(" ", font1));
                cellDescription.Border = 0;
                cellDescription.MinimumHeight = 15;
                _pdfTableHeader.AddCell(cellDescription);
            }

            if (modification != null)
            {
                PdfPCell cellProgram = new PdfPCell(new Phrase(modification.program ?? " ", font1));
                cellProgram.Border = 0;
                cellProgram.MinimumHeight = 15;
                _pdfTableHeader.AddCell(cellProgram);
            }
            else
            {
                PdfPCell cellProgram = new PdfPCell(new Phrase(" ", font1));
                cellProgram.Border = 0;
                cellProgram.MinimumHeight = 15;
                _pdfTableHeader.AddCell(cellProgram);
            }            

            PdfPCell cellClient = new PdfPCell(new Phrase(client.CuNo ?? " ", font1));    
            cellClient.Border = 0;
            cellClient.MinimumHeight = 15;
            _pdfTableHeader.AddCell(cellClient);

            PdfPCell cellCnt = new PdfPCell(new Phrase(" ", font1));       
            cellCnt.Border = 0;
            cellCnt.MinimumHeight = 15;
            _pdfTableHeader.AddCell(cellCnt);

            string formattedTime = ConvertDecimalMinutesToTimeFormat((double)timeSheet.TsMinutes);
            PdfPCell cellTime = new PdfPCell(new Phrase(formattedTime, font1));
            cellTime.Border = 0;
            cellTime.MinimumHeight = 15;
            _pdfTableHeader.AddCell(cellTime);

            _document.Add(_pdfTableHeader);           
        }
    }
    public partial class StaffTimeSheetSummaryFooterPage : PdfPageEventHelper
    {
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string? staffNo { get; set; }
        public string? staffName { get; set; }

        

        private void Title(Document _document)
        {
            PdfPTable _pdfTableHeader = new PdfPTable(9);
            _pdfTableHeader.WidthPercentage = 100;
            _pdfTableHeader.SetWidths(new float[] { 9f, 33f, 5f, 10f, 33f, 10f, 5f, 5f, 5f });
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
            _pdfTableHeader.AddCell(cellCnt);

            PdfPCell cellTime = new PdfPCell(new Phrase("Time", font1));
            cellTime.Border = 0;
            cellTime.PaddingTop = 10;
            _pdfTableHeader.AddCell(cellTime);

            _document.Add(_pdfTableHeader);
        }

        // Override the OnStartPage method
        public override void OnStartPage(PdfWriter writer, Document _document)
        {
            base.OnStartPage(writer, _document);
            Title(_document); // Call Title() at the start of every page
        }

        public override void OnEndPage(PdfWriter writer, Document _document)
        {
            base.OnEndPage(writer, _document);

            // Draw a horizontal line
            PdfContentByte cb = writer.DirectContent;
            cb.SetLineWidth(0.5f); // Set the line width (thickness)
            cb.MoveTo(0f, _document.PageSize.GetTop(35f)); // Set the start point (X, Y)
            cb.LineTo(_document.PageSize.Width - 25f, _document.PageSize.GetTop(35f)); // Set the end point (X, Y)
            cb.Stroke(); // Draw the line

            // Staff Timesheets Summary
            PdfPTable _pdfTableSummary = new PdfPTable(1);
            _pdfTableSummary.TotalWidth = 150;
            _pdfTableSummary.HorizontalAlignment = Element.ALIGN_LEFT;

            Font dateFont = FontFactory.GetFont("CIDFont", 10, Font.BOLD, new BaseColor(0, 0, 0));
            PdfPCell currentSummary = new PdfPCell(new Phrase(("Staff Timesheets Summary"), dateFont));
            currentSummary.Border = 0;
            _pdfTableSummary.AddCell(currentSummary);
            _pdfTableSummary.WriteSelectedRows(0, -1, 10, _document.PageSize.Height - 2, writer.DirectContent);

            // Date Range
            PdfPTable _pdfTableDateRange = new PdfPTable(1);
            _pdfTableDateRange.TotalWidth = 150;
            _pdfTableDateRange.HorizontalAlignment = Element.ALIGN_LEFT;

            Font dateRange = FontFactory.GetFont("CIDFont", 8, Font.BOLD, new BaseColor(0, 0, 0));
            PdfPCell cellDateRange = new PdfPCell(new Phrase(("Date Range"), dateRange));
            cellDateRange.Border = 0;
            _pdfTableDateRange.AddCell(cellDateRange);
            _pdfTableDateRange.WriteSelectedRows(-10, 10, 200, _document.PageSize.Height - 2, writer.DirectContent);

            // StartDateTime
            PdfPTable _pdfTableFromDate = new PdfPTable(1);
            _pdfTableFromDate.TotalWidth = 150;
            _pdfTableFromDate.HorizontalAlignment = Element.ALIGN_LEFT;

            Font dateFrom = FontFactory.GetFont("CIDFont", 8, Font.NORMAL, new BaseColor(0, 0, 0));
            PdfPCell cellDateFrom = new PdfPCell(new Phrase(StartDateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), dateFrom));
            cellDateFrom.Border = 0;
            _pdfTableFromDate.AddCell(cellDateFrom);
            _pdfTableFromDate.WriteSelectedRows(-10, 10, 250, _document.PageSize.Height - 2, writer.DirectContent);

            // EndDateTime
            PdfPTable _pdfTableEndDate = new PdfPTable(1);
            _pdfTableEndDate.TotalWidth = 150;
            _pdfTableEndDate.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell cellDateEnd = new PdfPCell(new Phrase(EndDateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), dateFrom));
            cellDateEnd.Border = 0;
            _pdfTableEndDate.AddCell(cellDateEnd);
            _pdfTableEndDate.WriteSelectedRows(-10, 10, 320, _document.PageSize.Height - 2, writer.DirectContent);

            // Staff
            PdfPTable _pdfStaff = new PdfPTable(1);
            _pdfStaff.TotalWidth = 250;
            Font staff = FontFactory.GetFont("CIDFont", 8, Font.BOLD, new BaseColor(0, 0, 0));
            _pdfStaff.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell cellStaff = new PdfPCell(new Phrase("Staff   "+ staffNo +"  "+"("+staffName+")", staff));
            cellStaff.Border = 0;            
            _pdfStaff.AddCell(cellStaff);
            _pdfStaff.WriteSelectedRows(-0, -1, 2, _document.PageSize.Height - 20, writer.DirectContent);

            // Page number
            PdfPTable _pdfTablePageNoDate = new PdfPTable(1);
            _pdfTablePageNoDate.WidthPercentage = 100;
            _pdfTablePageNoDate.TotalWidth = 450;
            _pdfTablePageNoDate.SetWidths(new float[] { 100 });

            int pageCount = writer.PageNumber;
            Font myFont2 = FontFactory.GetFont("CIDFont", 8, Font.BOLD, new BaseColor(0, 0, 0));

            PdfPCell pageNo = new PdfPCell(new Phrase("Page     " + pageCount.ToString(), myFont2));
            pageNo.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            pageNo.Border = 0;
            _pdfTablePageNoDate.AddCell(pageNo);
            _pdfTablePageNoDate.WriteSelectedRows(0, -1, 360, 13, writer.DirectContent);

            //Printed Date and Time Now
           
            PdfPTable _pdfTableDateTime = new PdfPTable(1);
            _pdfTableDateTime.TotalWidth = 150;
            _pdfTableDateTime.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPTable _pdfTablePrinted = new PdfPTable(1);
            _pdfTablePrinted.TotalWidth = 150;
            _pdfTablePrinted.HorizontalAlignment = Element.ALIGN_LEFT;

            Font date = FontFactory.GetFont("Helvetica", 8, Font.NORMAL, new BaseColor(0, 0, 0));

            PdfPCell printed = new PdfPCell(new Phrase("Printed", date));
            printed.Border = 0;
            _pdfTablePrinted.AddCell(printed);
            _pdfTablePrinted.WriteSelectedRows(0, -1, 90, 13, writer.DirectContent);

            PdfPCell currentDateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yy hh:mm:ss"), date));
            currentDateCell.Border = 0;
            _pdfTableDateTime.AddCell(currentDateCell);            

            _pdfTableDateTime.WriteSelectedRows(0, -1, 120, 13, writer.DirectContent);            
        }
    }
}