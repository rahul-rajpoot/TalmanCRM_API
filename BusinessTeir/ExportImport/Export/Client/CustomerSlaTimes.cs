using Business.Facade;
using BusinessTeir.ExportImport.Export.TimeSheet;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.ReportingServices.Interfaces;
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
            SpClient client = this._ctx.SpClients.FirstOrDefault(client => client.CuRecno == cuRecNo);

            SpContract spContract = this._ctx.SpContracts.FirstOrDefault(contract => contract.CoCurecno == cuRecNo && contract.CoType == "SLA");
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

            _document = new Document(PageSize.A4, 20f, 90f, 15f, 30f);
            _document.SetPageSize(PageSize.A4.Rotate());
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);

            _document.Open();

            var footer = new CustSLATimesFooterPage();
            writer.PageEvent = footer;


            PdfPTable _pdfTableHeading = new PdfPTable(1);
            _pdfTableHeading.WidthPercentage = 100;
            _pdfTableHeading.SetWidths(new float[] { 100f });

            PdfPTable _pdfTableHeadingDetails = new PdfPTable(2);
            _pdfTableHeadingDetails.WidthPercentage = 100;
            _pdfTableHeadingDetails.SetWidths(new float[] { 50f, 50f });


            Font bigFont = FontFactory.GetFont("Verdana", 12.5f, Font.BOLD, new BaseColor(0, 0, 0));
            Font boldFont = FontFactory.GetFont("Verdana", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));
            Font normalFont = FontFactory.GetFont("Verdana", 8.5f, Font.NORMAL, new BaseColor(0, 0, 0));

            PdfPCell currentSummary = new PdfPCell(new Phrase(("Customer SLA Times - Summary Report"), bigFont));
            currentSummary.HorizontalAlignment = Element.ALIGN_CENTER;
            currentSummary.Border = 0;
            currentSummary.PaddingLeft=40;
            _pdfTableHeading.AddCell(currentSummary);
            _document.Add(_pdfTableHeading);


            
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
                dateRange.Add(new Chunk("             " + endDateTime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), normalFont));

                PdfPCell Date = new PdfPCell(dateRange);
                Date.Border = 0;
                Date.PaddingTop = 5;
                _pdfTableHeadingDetails.AddCell(Date);

                Phrase supportHours = new Phrase();
                supportHours.Add(new Chunk("                                                                   "+"Support hours", boldFont));
                supportHours.Add(new Chunk("       "+spContract.CoSupphrs.ToString(), normalFont));
                supportHours.Add(new Chunk("  hrs per year", normalFont));

                PdfPCell Hours = new PdfPCell(supportHours);
                Hours.Border = 0;
                Hours.PaddingTop = 5;
                _pdfTableHeadingDetails.AddCell(Hours);

                _document.Add(_pdfTableHeadingDetails);
            

            PdfPTable _pdfTableTitle = new PdfPTable(11);
            _pdfTableTitle.WidthPercentage = 100;
            _pdfTableTitle.SetWidths(new float[] { 7.5f, 7.5f, 7.5f, 8.5f, 6.5f, 11f, 29f, 8f, 7f, 10f, 5f });
            Font font1 = FontFactory.GetFont("verdena", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));
            Font fontNormal = FontFactory.GetFont("verdena", 8.5f, Font.NORMAL, new BaseColor(0, 0, 0));


            PdfPTable _pdfTable = new PdfPTable(1);
            _pdfTable.WidthPercentage = 100;
            _pdfTable.SetWidths(new float[] { 100 });
            Font font = FontFactory.GetFont("verdena", 8.5f, Font.BOLD, new BaseColor(0, 0, 0));

            PdfPCell clientCode = new PdfPCell(new Phrase("Client \nCode", font1));
            clientCode.Border = 0;
            clientCode.PaddingTop = 5;
            _pdfTableTitle.AddCell(clientCode);

            PdfPCell srNo = new PdfPCell(new Phrase("SR no", font1));
            srNo.Border = 0;
            srNo.PaddingTop = 5;    
            _pdfTableTitle.AddCell(srNo);

            PdfPCell modNo = new PdfPCell(new Phrase("Mod No", font1));
            modNo.Border = 0;
            modNo.PaddingTop = 5;
            _pdfTableTitle.AddCell(modNo);

            PdfPCell categoryProg = new PdfPCell(new Phrase("Category\n/ Program", font1));
            categoryProg.Border = 0;
            categoryProg.PaddingTop = 5;
            _pdfTableTitle.AddCell(categoryProg);

            PdfPCell type = new PdfPCell(new Phrase("   Type", font1));
            type.Border = 0;
            type.HorizontalAlignment = Element.ALIGN_LEFT;
            type.PaddingTop = 5;
            _pdfTableTitle.AddCell(type);

            PdfPCell timesheetDate = new PdfPCell(new Phrase("Timesheet date", font1));
            timesheetDate.Border = 0;
            timesheetDate.PaddingTop = 5;
            _pdfTableTitle.AddCell(timesheetDate);

            PdfPCell description = new PdfPCell(new Phrase("Description", font1));
            description.Border = 0;
            description.PaddingTop = 5;
            _pdfTableTitle.AddCell(description);

            PdfPCell softwareUpdate = new PdfPCell(new Phrase("Software update", font1));
            softwareUpdate.Border = 0;
            softwareUpdate.PaddingTop = 5;
            _pdfTableTitle.AddCell(softwareUpdate);

            PdfPCell generalSupport = new PdfPCell(new Phrase("General support", font1));
            generalSupport.Border = 0;
            generalSupport.PaddingTop = 5;
            _pdfTableTitle.AddCell(generalSupport);

            PdfPCell quoteApporvedWork = new PdfPCell(new Phrase("Quote Approved Work", font1));
            quoteApporvedWork.Border = 0;
            quoteApporvedWork.PaddingTop = 5;
            _pdfTableTitle.AddCell(quoteApporvedWork);

            PdfPCell total = new PdfPCell(new Phrase("Total", font1));
            total.Border = 0;
            total.HorizontalAlignment = Element.ALIGN_RIGHT;
            total.PaddingTop = 5;
            _pdfTableTitle.AddCell(total);

            _document.Add(_pdfTableTitle);
            decimal totalMinutes = 0m; 
            decimal totalSoftwareUpdateMinutes = 0m;
            decimal totalGeneralSupport = 0m;
            decimal totalQuoteApprovedWork = 0m;

            PdfPCell cell = new PdfPCell(new Phrase(""));
            cell.Border = 0;
            cell.MinimumHeight = -2;
            _pdfTable.AddCell(cell);
            _document.Add(_pdfTable);

            int count = 1;
            foreach (var timeSheetFilterDate in timeSheet)
            {
                var request = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno.Equals(timeSheetFilterDate.TsSrrecno));

                int SoftwareUpdateSum = (!request.SrTmF &&
                    (request.SrCosttyp.Trim().ToUpper() != "QUOTE" ||
                    request.SrQuostat.Trim().ToUpper() != "QUOTE ACC") &&
                    request.SrBugfix.Trim().ToUpper() == "Y")
                    ? (int)timeSheetFilterDate.TsMinutes
                    : 0;

                int GeneralSupportSum = (!request.SrTmF &&
                (request.SrCosttyp.Trim().ToUpper() != "QUOTE" ||
                request.SrQuostat.Trim().ToUpper() != "QUOTE ACC") &&
                request.SrBugfix.Trim().ToUpper() != "Y")
                ? (int)timeSheetFilterDate.TsMinutes
                : 0;

                int QuoteApprovedWorkSum = (request.SrTmF &&
                    request.SrCosttyp.Trim().ToUpper() == "QUOTE" &&
                    request.SrQuostat.Trim().ToUpper() == "QUOTE ACC")
                    ? (int)timeSheetFilterDate.TsMinutes
                    : 0;

                totalSoftwareUpdateMinutes += SoftwareUpdateSum; 
                totalGeneralSupport += GeneralSupportSum; 
                totalQuoteApprovedWork += QuoteApprovedWorkSum; 

                totalMinutes += timeSheetFilterDate.TsMinutes; 

                header(timeSheetFilterDate, cuRecNo, writer, count);
                count++;
            }

            PdfContentByte cb = writer.DirectContent;
            float yPos1 = cb.PdfDocument.GetVerticalPosition(true);
            cb.SetLineWidth(0.5f);
            cb.MoveTo(_document.LeftMargin, yPos1 - 0);
            cb.LineTo(_document.PageSize.Width - _document.RightMargin, yPos1 - 0);
            cb.Stroke();


            PdfPTable Table = new PdfPTable(11);
            Table.WidthPercentage = 100;
            Table.SetWidths(new float[] { 7.5f, 7.5f, 7.5f, 8.5f, 6.5f, 11f, 29f, 8f, 7f, 10f, 5f });
            Font finalFont = FontFactory.GetFont("verdena", 8f, Font.NORMAL, new BaseColor(0, 0, 0));

            for (int i = 0; i < 7; i++)
            {
                PdfPCell emptyCell = new PdfPCell(new Phrase("", finalFont));
                emptyCell.Border = PdfPCell.NO_BORDER;
                Table.AddCell(emptyCell);
            }
            string formattedSoftwareUpdateTime = ConvertDecimalMinutesToTimeFormat((double)totalSoftwareUpdateMinutes);
            PdfPCell TotalSwUpdate = new PdfPCell(new Phrase(formattedSoftwareUpdateTime, finalFont));
            TotalSwUpdate.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            TotalSwUpdate.Border = PdfPCell.NO_BORDER;
            Table.AddCell(TotalSwUpdate);

            string formattedTotalGenSupport = ConvertDecimalMinutesToTimeFormat((double)totalGeneralSupport);
            PdfPCell TotalGenSupport = new PdfPCell(new Phrase(formattedTotalGenSupport, finalFont));
            TotalGenSupport.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            TotalGenSupport.Border = PdfPCell.NO_BORDER;
            Table.AddCell(TotalGenSupport);

            string formattedTotalQuoteApporvedWork = ConvertDecimalMinutesToTimeFormat((double)totalQuoteApprovedWork);
            PdfPCell TotalQuoteApporvedWork = new PdfPCell(new Phrase(formattedTotalQuoteApporvedWork, finalFont));
            TotalQuoteApporvedWork.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            TotalQuoteApporvedWork.Border = PdfPCell.NO_BORDER;
            Table.AddCell(TotalQuoteApporvedWork);

            string formattedTime = ConvertDecimalMinutesToTimeFormat((double)totalMinutes);
            PdfPCell Total = new PdfPCell(new Phrase(formattedTime, finalFont));
            Total.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            Total.Border = PdfPCell.NO_BORDER;
            Table.AddCell(Total);

            _document.Add(Table);

            _document.Close();
            return _memoryStream.ToArray();
        }

        private void header(SpTimesheet timeSheet, int? cuRecNo, PdfWriter writer,int count)
        {
            
            PdfPTable _pdfTableTitle = new PdfPTable(11);
            _pdfTableTitle.WidthPercentage = 100;
            _pdfTableTitle.SetWidths(new float[] { 7.5f, 7.5f, 7.5f, 8.5f, 6.5f, 11f, 29f, 8f, 7f, 10f, 5f });
            Font font1 = FontFactory.GetFont("verdena", 8.5f, Font.NORMAL, new BaseColor(0, 0, 0));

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
            int SoftwareUpdateSum = (!request.SrTmF &&
                (request.SrCosttyp.Trim().ToUpper() != "QUOTE" ||
                request.SrQuostat.Trim().ToUpper() != "QUOTE ACC") &&
                request.SrBugfix.Trim().ToUpper() == "Y")
                ? (int)timeSheet.TsMinutes
                : 0;

            int GeneralSupportSum = (!request.SrTmF &&
                (request.SrCosttyp.Trim().ToUpper() != "QUOTE" ||
                request.SrQuostat.Trim().ToUpper() != "QUOTE ACC") &&
                request.SrBugfix.Trim().ToUpper() != "Y")
                ? (int)timeSheet.TsMinutes
                : 0;

            int QuoteApprovedWorkSum = (request.SrTmF &&
                request.SrCosttyp.Trim().ToUpper() == "QUOTE" &&
                request.SrQuostat.Trim().ToUpper() == "QUOTE ACC")
                ? (int)timeSheet.TsMinutes
                : 0;

            SpClient clients = this._ctx.SpClients.FirstOrDefault(client => client.CuRecno == cuRecNo);

            if (count == 1)
            {
                PdfPCell clientCode = new PdfPCell(new Phrase(clients.CuNo.ToString() ?? "", font1));
                clientCode.Border = 0;
                //clientCode.PaddingTop = 1.5f;
                _pdfTableTitle.AddCell(clientCode);
            }
            else {
                PdfPCell clientCode = new PdfPCell(new Phrase(" ", font1));
                clientCode.Border = 0;
                //clientCode.PaddingTop = 1.5f;
                _pdfTableTitle.AddCell(clientCode);
            }
            
                      
            PdfPCell srNo = new PdfPCell(new Phrase(request.SrNo.Trim().ToString() ?? " ", font1));
            srNo.Border = 0;
            //srNo.PaddingTop = 1.5f;
            _pdfTableTitle.AddCell(srNo);

            PdfPCell modNo = new PdfPCell(new Phrase(timeSheet.TsMorecno == 0 ? " " : timeSheet.TsMorecno.ToString() ?? " ", font1));
            modNo.Border = 0;
            //modNo.PaddingTop = 1.5f;
            _pdfTableTitle.AddCell(modNo);

            if (modification != null)
            {
                if (modification.program != null)
                {
                    PdfPCell cellProgram = new PdfPCell(new Phrase(modification.program ?? "", font1));
                    cellProgram.Border = 0;
                    //cellProgram.PaddingTop = 1.5f;
                    _pdfTableTitle.AddCell(cellProgram);
                }
            }
            else
            {
                PdfPCell cellProgram = new PdfPCell(new Phrase("", font1));
                cellProgram.Border = 0;
                //cellProgram.PaddingTop = 1.5f;
                _pdfTableTitle.AddCell(cellProgram);
            }
                        
            string chargable = "";
            string bug = "";

            if (request.SrTmF == true)
            {
                chargable = "  C";
            }
            else
            {
                chargable = "";
            }

            if (request.SrBugfix == "T")
            {
                bug = "T";
            }
            else if (request.SrBugfix == "Y")
            {
                bug = "Y";
            }
            else
            {
                bug = "N";
            }

            PdfPTable nestedTable = new PdfPTable(2);
            nestedTable.WidthPercentage = 100f; 

            PdfPCell chargableCell = new PdfPCell(new Phrase(chargable, font1));
            chargableCell.Border = 0; 
            chargableCell.HorizontalAlignment = Element.ALIGN_CENTER;
            nestedTable.AddCell(chargableCell);

            PdfPCell bugCell = new PdfPCell(new Phrase(bug, font1));
            bugCell.Border = 0; 
            bugCell.HorizontalAlignment = Element.ALIGN_LEFT; 
            nestedTable.AddCell(bugCell);

            PdfPCell cellType = new PdfPCell(nestedTable);
            cellType.Border = 0; 
            //cellType.PaddingTop = 1.5f;
            _pdfTableTitle.AddCell(cellType);

            PdfPCell timesheetDate = new PdfPCell(new Phrase(timeSheet.TsSttime.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), font1));
            timesheetDate.Border = 0;
            //timesheetDate.PaddingTop = 1.5f;
            _pdfTableTitle.AddCell(timesheetDate);

            if (modification !=null)
            {
                PdfPCell description = new PdfPCell(new Phrase(modification.MoGendesc ?? " ", font1));
                description.Border = 0;
                //description.PaddingTop = 1.5f;
                _pdfTableTitle.AddCell(description);
            }
            else
            {
                PdfPCell description = new PdfPCell(new Phrase(" ", font1));
                description.Border = 0;
                //description.PaddingTop = 1.5f;
                _pdfTableTitle.AddCell(description);
            }
           
            string formattedSoftwareUpdate = ConvertDecimalMinutesToTimeFormat((double)SoftwareUpdateSum);
            string displaySoftwareUpdate = formattedSoftwareUpdate == "00:00" ? " " : formattedSoftwareUpdate;
            PdfPCell softwareUpdate = new PdfPCell(new Phrase(displaySoftwareUpdate, font1));
            softwareUpdate.Border = 0;
            softwareUpdate.HorizontalAlignment = Element.ALIGN_CENTER;
            //softwareUpdate.PaddingTop = 1.5f;
            _pdfTableTitle.AddCell(softwareUpdate);

            string formattedgeneralSupport = ConvertDecimalMinutesToTimeFormat((double)GeneralSupportSum);
            string displaygeneralSupport = formattedgeneralSupport == "00:00" ? " " : formattedgeneralSupport;
            PdfPCell generalSupport = new PdfPCell(new Phrase(displaygeneralSupport.ToString() ?? " ", font1));
            generalSupport.Border = 0;
            //generalSupport.PaddingTop = 1.5f;
            _pdfTableTitle.AddCell(generalSupport);

            string formattedquoteApporvedWork = ConvertDecimalMinutesToTimeFormat((double)QuoteApprovedWorkSum);
            string displayquoteApporvedWork = formattedquoteApporvedWork == "00:00" ? " " : formattedquoteApporvedWork;
            PdfPCell quoteApporvedWork = new PdfPCell(new Phrase(displayquoteApporvedWork.ToString() ?? " ", font1));
            quoteApporvedWork.Border = 0;
            //quoteApporvedWork.PaddingTop = 1.5f;
            _pdfTableTitle.AddCell(quoteApporvedWork);

            string formattedTime = ConvertDecimalMinutesToTimeFormat((double)timeSheet.TsMinutes);
            PdfPCell total = new PdfPCell(new Phrase(formattedTime ?? " ", font1));
            total.HorizontalAlignment = Element.ALIGN_RIGHT;
            total.Border = 0;
            //total.PaddingTop = 1.5f;   
            _pdfTableTitle.AddCell(total);

            _document.Add(_pdfTableTitle);
            
        }
    }
    public partial class CustSLATimesFooterPage : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document _document)
        {
            base.OnEndPage(writer, _document);
            Font bigFont = FontFactory.GetFont("CIDFont", 10.5f, Font.BOLD, new BaseColor(0, 0, 0));
            Font boldFont = FontFactory.GetFont("CIDFont", 8, Font.BOLD, new BaseColor(0, 0, 0));
            Font normalFont = FontFactory.GetFont("CIDFont", 8, Font.NORMAL, new BaseColor(0, 0, 0));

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

            PdfPCell printed = new PdfPCell(new Phrase("         SLA_PDF   Printed", normalFont));
            printed.Border = 0;
            _pdfTablePrinted.AddCell(printed);
            _pdfTablePrinted.WriteSelectedRows(0, -1, 3, 13, writer.DirectContent);

            PdfPCell currentDateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yy  hh:mm:ss tt"), normalFont));
            currentDateCell.Border = 0;
            _pdfTableDateTime.AddCell(currentDateCell);

            _pdfTableDateTime.WriteSelectedRows(0, -1, 100, 13, writer.DirectContent);
        }
    }
}