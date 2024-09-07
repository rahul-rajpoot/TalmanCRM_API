using Business.Facade;
using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;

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
        
      
        public PdfPCell _pdfPCell;

        public MemoryStream _memoryStream = new MemoryStream();
        #endregion
        public byte[] PrintReleaseNotes(ModificationListEnvelope spModifications, SpMajorRelease majorReleases)
        {
            List<SpModification> releseNotes = spModifications.results.ToList();

            #region
            _document = new Document(PageSize.A4, 30f, 30f, 30f, 30f);
            _document.SetPageSize(PageSize.A4.Rotate());
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);
            _document.Open();

            writer.PageEvent = new FooterPage();          

            #endregion
            header(majorReleases);
            releseData(releseNotes);
            
            _document.Close();
            return _memoryStream.ToArray();
        }       
        private void header(SpMajorRelease majorReleases)
        {
            PdfPTable _pdfTableHeader = new PdfPTable(2);
            _pdfTableHeader.WidthPercentage = 100;
            _pdfTableHeader.SetWidths(new float[] { 5f, 95f });
            Font font1 = FontFactory.GetFont("verdena", 21.6f, Font.BOLD, new BaseColor(255, 255, 255));

            //PdfPCell cellImg = new PdfPCell();
            //string filePath = "C:/inetpub/wwwroot/Talman_Crm_Template/World.png";
            //string imgCombine = System.IO.Path.Combine(filePath);
            //Image img = Image.GetInstance(imgCombine);
            ////cellImg.MinimumHeight = 38;
            //cellImg.BackgroundColor = new BaseColor(67, 67, 67);
            //cellImg.PaddingLeft = 11;
            //cellImg.PaddingTop = 8;
            //cellImg.AddElement(img);
            //cellImg.Border = 0;
            //_pdfTableHeader.AddCell(cellImg);

            //PdfPCell cellImg = new PdfPCell();
            //// Retrieve the document print template from the repository
            //DocumentPrintTemplate documentPrintTemplate = this._btx.GetDocumentPrintTemplatesManager().GetDocumentPrintTemplatesRepository().getDetails("ReleaseNotesWorldLogo");
            //Image companyLogo = Image.GetInstance(documentPrintTemplate.TemplateFileBody);

            //cellImg.BackgroundColor = new BaseColor(67, 67, 67);
            //cellImg.PaddingLeft = 11;
            //cellImg.PaddingTop = 8;
            //cellImg.Border = 0;
            //cellImg.AddElement(companyLogo);
            //_pdfTableHeader.AddCell(cellImg);

            //PdfPCell cell = new PdfPCell(new Phrase("Talman Modification Release Notes - "+ majorReleases.MrRelno, font1));
            //cell.BackgroundColor = new BaseColor(67, 67, 67);
            //cell.MinimumHeight = 38f;
            //cell.PaddingLeft = 10;
            //cell.Border = 0;
            //cell.PaddingTop = 5;
            //_pdfTableHeader.AddCell(cell);

            //_document.Add(_pdfTableHeader);           
        }
        private void releseData(List<SpModification> releseNotes)
        {
            PdfPTable _pdfTableClassChanges = new PdfPTable(2);
            _pdfTableClassChanges.WidthPercentage = 95;
            _pdfTableClassChanges.SetWidths(new float[] { 3.7f, 96.3f });

            PdfPTable _pdfTableDbChanges = new PdfPTable(2);
            _pdfTableDbChanges.WidthPercentage = 95;
            _pdfTableDbChanges.SetWidths(new float[] { 3.7f, 96.3f });

            PdfPTable _pdfTableProgChanges = new PdfPTable(2);
            _pdfTableProgChanges.WidthPercentage = 95;
            _pdfTableProgChanges.SetWidths(new float[] { 3.7f, 96.3f });


            Font font1 = FontFactory.GetFont("verdena", 21.6f, Font.NORMAL, new BaseColor(72, 110, 145));
            Font font2 = FontFactory.GetFont("verdena", 20.3f, Font.BOLD, new BaseColor(72, 110, 145));

            List<SpModification> classChangeList = new List<SpModification>();
            List<SpModification> dBChangeList = new List<SpModification>();
            List<SpModification> progChangeList = new List<SpModification>();
            foreach (var item in releseNotes)
            {
                if (item.TargetType == "VCX")
                {
                    classChangeList.Add(item);
                }
                if (item.TargetType == "DBC" || item.TargetType == "DBF")
                {
                    dBChangeList.Add(item);
                }
                if (item.TargetType == "APP" || item.TargetType == "FXP" || item.TargetType == "MPX" || item.TargetType == "MPR" || item.TargetType == "EXE")
                {
                    progChangeList.Add(item);
                }
            }

            if (classChangeList!=null && classChangeList.Count > 0)
            {

                DocumentPrintTemplate documentPrintTemplate = this._btx.GetDocumentPrintTemplatesManager().GetDocumentPrintTemplatesRepository().getDetails("ReleaseNotesSummaryLogo");
                Image companyLogo = Image.GetInstance(documentPrintTemplate.TemplateFileBody);

                PdfPCell cellImg = new PdfPCell();               
                cellImg.MinimumHeight = 10;
                cellImg.PaddingTop = 11;
                cellImg.Border = 0;
                cellImg.AddElement(companyLogo);
                _pdfTableClassChanges.AddCell(cellImg);

                PdfPCell cellClassChanges = new PdfPCell(new Phrase("Class Changes", font2));
                cellClassChanges.MinimumHeight = 38f;
                cellClassChanges.PaddingTop = 10;
                cellClassChanges.Border = 0;
                _pdfTableClassChanges.AddCell(cellClassChanges);

                PdfPCell cellDummy = new PdfPCell(new Phrase());
                cellDummy.Border = 0;
                cellDummy.BorderWidthTop = 0.5f;
                cellDummy.BorderColor = new BaseColor(192, 192, 192);
                _pdfTableClassChanges.AddCell(cellDummy);

                PdfPCell cell = new PdfPCell(new Phrase());
                cell.Border = 0;
                cell.MinimumHeight = 12;
                cell.BorderWidthTop = 0.5f;
                cell.BorderColor = new BaseColor(192, 192, 192);
                cell.PaddingLeft = 40f;
                _pdfTableClassChanges.AddCell(cell);              

                _document.Add(_pdfTableClassChanges);

                releseNoteClassListData(classChangeList);

            }
            if (dBChangeList != null && dBChangeList.Count > 0)
            {
                if (classChangeList != null && classChangeList.Count > 0)
                {
                    _document.NewPage();
                }
                DocumentPrintTemplate documentPrintTemplate = this._btx.GetDocumentPrintTemplatesManager().GetDocumentPrintTemplatesRepository().getDetails("ReleaseNotesSummaryLogo");
                Image companyLogo = Image.GetInstance(documentPrintTemplate.TemplateFileBody);

                PdfPCell cellImg = new PdfPCell();                
                cellImg.MinimumHeight = 10;
                cellImg.PaddingTop = 11;
                cellImg.Border = 0;
                cellImg.AddElement(companyLogo);
                _pdfTableDbChanges.AddCell(cellImg);

                PdfPCell cellClassChanges = new PdfPCell(new Phrase("Database Changes", font2));
                cellClassChanges.MinimumHeight = 38f;
                cellClassChanges.PaddingTop = 10;
                cellClassChanges.Border = 0;
                _pdfTableDbChanges.AddCell(cellClassChanges);

                PdfPCell cellDummy = new PdfPCell(new Phrase());
                cellDummy.Border = 0;
                cellDummy.BorderWidthTop = 0.5f;
                cellDummy.BorderColor = new BaseColor(192, 192, 192);
                _pdfTableDbChanges.AddCell(cellDummy);


                PdfPCell cell = new PdfPCell(new Phrase());
                cell.Border = 0;
                cell.MinimumHeight = 12;
                cell.BorderWidthTop = 0.5f;
                cell.BorderColor = new BaseColor(192, 192, 192);
                cell.PaddingLeft = 40f;
                _pdfTableDbChanges.AddCell(cell);

                _document.Add(_pdfTableDbChanges);

                releseNoteClassListData(dBChangeList);

            }
            if (progChangeList != null && progChangeList.Count > 0)
            {
                if (dBChangeList != null && dBChangeList.Count > 0)
                {
                    _document.NewPage();
                }
                if (classChangeList != null && classChangeList.Count > 0)
                {
                    _document.NewPage();
                }
                DocumentPrintTemplate documentPrintTemplate = this._btx.GetDocumentPrintTemplatesManager().GetDocumentPrintTemplatesRepository().getDetails("ReleaseNotesSummaryLogo");
                Image companyLogo = Image.GetInstance(documentPrintTemplate.TemplateFileBody);

                PdfPCell cellImg = new PdfPCell();                
                cellImg.MinimumHeight = 10;
                cellImg.PaddingTop = 11;
                cellImg.Border = 0;
                cellImg.AddElement(companyLogo);
                _pdfTableProgChanges.AddCell(cellImg);

                PdfPCell cellClassChanges = new PdfPCell(new Phrase("Program Changes", font2));
                cellClassChanges.MinimumHeight = 38f;
                cellClassChanges.PaddingTop = 10;
                cellClassChanges.Border = 0;
                _pdfTableProgChanges.AddCell(cellClassChanges);

                PdfPCell cellDummy = new PdfPCell(new Phrase());
                cellDummy.Border = 0;
                cellDummy.BorderWidthTop = 0.5f;
                cellDummy.BorderColor = new BaseColor(192, 192, 192);
                _pdfTableProgChanges.AddCell(cellDummy);

                PdfPCell cell = new PdfPCell(new Phrase());
                cell.Border = 0;
                cell.MinimumHeight = 12;
                cell.BorderWidthTop = 0.5f;
                cell.BorderColor = new BaseColor(192, 192, 192);
                cell.PaddingLeft = 40f;
                _pdfTableProgChanges.AddCell(cell);
                _document.Add(_pdfTableProgChanges);

                releseNoteClassListData(progChangeList);
            }
        }
        private void releseNoteClassListData(List<SpModification> Lists)
        {
            PdfPTable _pdfTableClass = new PdfPTable(6);
            _pdfTableClass.WidthPercentage = 95;
            _pdfTableClass.SetWidths(new float[] { 6f, 12f, 23f, 8f, 10f, 41f });
            Font font1 = FontFactory.GetFont("verdena", 11.8f, Font.BOLD, new BaseColor(255, 255, 255));                      

            PdfPCell cellModNo = new PdfPCell(new Phrase("Mod No", font1));
            cellModNo.MinimumHeight = 38f;
            cellModNo.PaddingTop = 5;
            cellModNo.PaddingLeft = 7f;
            cellModNo.BackgroundColor = new BaseColor(83, 83, 83);
            cellModNo.BorderColor = new BaseColor(255, 255, 255);
            _pdfTableClass.AddCell(cellModNo);

            PdfPCell cellProgram = new PdfPCell(new Phrase("Program", font1));
            cellProgram.MinimumHeight = 38f;
            cellProgram.PaddingTop = 5;
            cellProgram.PaddingLeft = 7f;
            cellProgram.BackgroundColor = new BaseColor(83, 83, 83);
            cellProgram.BorderColor = new BaseColor(255, 255, 255);
            _pdfTableClass.AddCell(cellProgram);

            PdfPCell cellName = new PdfPCell(new Phrase("Name", font1));
            cellName.MinimumHeight = 38f;
            cellName.PaddingTop = 5;
            cellName.PaddingLeft = 7f;
            cellName.BackgroundColor = new BaseColor(83, 83, 83);
            cellName.BorderColor = new BaseColor(255, 255, 255);
            _pdfTableClass.AddCell(cellName);

            PdfPCell cellVersion = new PdfPCell(new Phrase("Version", font1));
            cellVersion.MinimumHeight = 38f;
            cellVersion.PaddingTop = 5;
            cellVersion.PaddingLeft = 7f;
            cellVersion.BackgroundColor = new BaseColor(83, 83, 83);
            cellVersion.BorderColor = new BaseColor(255, 255, 255);
            _pdfTableClass.AddCell(cellVersion);

            PdfPCell cellCompleted = new PdfPCell(new Phrase("Completed", font1));
            cellCompleted.MinimumHeight = 38f;
            cellCompleted.PaddingTop = 5;
            cellCompleted.PaddingLeft = 7f;
            cellCompleted.BackgroundColor = new BaseColor(83, 83, 83);
            cellCompleted.BorderColor = new BaseColor(255, 255, 255);
            _pdfTableClass.AddCell(cellCompleted);

            PdfPCell cellNotes = new PdfPCell(new Phrase("Notes", font1));
            cellNotes.MinimumHeight = 38f;
            cellNotes.PaddingTop = 5;
            cellNotes.PaddingLeft = 7f;
            cellNotes.BackgroundColor = new BaseColor(83, 83, 83);
            cellNotes.BorderColor = new BaseColor(255, 255, 255);
            _pdfTableClass.AddCell(cellNotes);

            _document.Add(_pdfTableClass);

            foreach (SpModification list in Lists)
            {
                PdfPTable _pdfTableClassData = new PdfPTable(6);
                _pdfTableClassData.WidthPercentage = 95;
                _pdfTableClassData.SetWidths(new float[] { 6f, 12f, 23f, 8f, 10f, 41f });
                Font font = FontFactory.GetFont("verdena", 11.8f, Font.NORMAL, new BaseColor(85, 85, 85));

                // Determine if the current row is odd
                bool isOddRow = Lists.IndexOf(list) % 2 == 0;

                // Set the background color for odd rows
                BaseColor backgroundColor = isOddRow ? new BaseColor(248, 248, 248) : BaseColor.White;

                PdfPCell cellModNoData = new PdfPCell(new Phrase(list.MoNo ?? " ", font));
                cellModNoData.BackgroundColor = backgroundColor;
                cellModNoData.MinimumHeight = 25f;
                cellModNoData.BorderColor = new BaseColor(235, 235, 235);
                _pdfTableClassData.AddCell(cellModNoData);

                PdfPCell cellProgramData = new PdfPCell(new Phrase(list.program ?? " ", font));
                cellProgramData.PaddingLeft = 7;
                cellProgramData.BackgroundColor = backgroundColor;
                cellProgramData.MinimumHeight = 25f;
                cellProgramData.BorderColor = new BaseColor(235, 235, 235);
                _pdfTableClassData.AddCell(cellProgramData);

                PdfPCell cellNameData = new PdfPCell(new Phrase(list.RelNoteName ?? " ", font));
                cellNameData.PaddingLeft = 7;
                cellNameData.BackgroundColor = backgroundColor;
                cellNameData.MinimumHeight = 25f;
                cellNameData.BorderColor = new BaseColor(235, 235, 235);
                _pdfTableClassData.AddCell(cellNameData);

                PdfPCell cellVersionData = new PdfPCell(new Phrase(list.MoVerscom ?? " ", font));
                cellVersionData.PaddingLeft = 7;
                cellVersionData.BackgroundColor = backgroundColor;
                cellVersionData.MinimumHeight = 25f;
                cellVersionData.BorderColor = new BaseColor(235, 235, 235);
                _pdfTableClassData.AddCell(cellVersionData);

                PdfPCell cellCompletedData = new PdfPCell(new Phrase(list.MoDatecom.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), font));
                cellCompletedData.PaddingLeft = 7;
                cellCompletedData.BackgroundColor = backgroundColor;
                cellCompletedData.MinimumHeight = 25f;
                cellCompletedData.BorderColor = new BaseColor(235, 235, 235);
                _pdfTableClassData.AddCell(cellCompletedData);

                PdfPCell cellNotesData = new PdfPCell(new Phrase(list.MoRelinfo ?? " ", font));
                cellNotesData.PaddingLeft = 7;
                cellNotesData.BackgroundColor = backgroundColor;
                cellNotesData.MinimumHeight = 25f;
                cellNotesData.BorderColor = new BaseColor(235, 235, 235);
                _pdfTableClassData.AddCell(cellNotesData);

                _document.Add(_pdfTableClassData);
            }
        }
    }    
    public partial class FooterPage : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document _document)
        {
            PdfPTable _pdfTablePageNoDate = new PdfPTable(1);
            _pdfTablePageNoDate.WidthPercentage = 100;
            _pdfTablePageNoDate.TotalWidth = 450;
            _pdfTablePageNoDate.SetWidths(new float[] { 100 });

            int pageCount;
            pageCount = writer.PageNumber;
            int Count = 1;
            Font myFont2 = FontFactory.GetFont("Helvetica", 8, Font.NORMAL, new BaseColor(0, 0, 0));

            PdfPCell pageNo = new PdfPCell(new Phrase("Page " + pageCount.ToString(), myFont2));
            pageNo.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            pageNo.Border = 0;
            _pdfTablePageNoDate.AddCell(pageNo);
            _pdfTablePageNoDate.WriteSelectedRows(0, -1, 350, 20, writer.DirectContent);

            // Table for Date and Time at the top left
            PdfPTable _pdfTableDateTime = new PdfPTable(1);
            _pdfTableDateTime.TotalWidth = 150;
            _pdfTableDateTime.HorizontalAlignment = Element.ALIGN_LEFT;

            Font dateFont = FontFactory.GetFont("Helvetica", 8, Font.NORMAL, new BaseColor(0, 0, 0));
            PdfPCell currentDateCell = new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yy, hh:mm tt"), dateFont));
            currentDateCell.Border = 0;
            _pdfTableDateTime.AddCell(currentDateCell);

            _pdfTableDateTime.WriteSelectedRows(0, -1, 20, _document.PageSize.Height - 13, writer.DirectContent);
        }
    }
}