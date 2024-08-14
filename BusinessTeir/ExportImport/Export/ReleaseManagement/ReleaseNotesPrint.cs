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

            #endregion
            header(majorReleases);
            releseData(releseNotes);
            //foreach (SpModification releseNote in releseNotes)
            //{
            //    if (releseNote.TargetType == "VCX")
            //    {
            //        releseData(releseNote);
            //    }


            //}
            _document.Close();
            return _memoryStream.ToArray();
        }       
        private void header(SpMajorRelease majorReleases)
        {
            //SpMajorRelease spMajorRelease = _btx.GetMajorReleaseManager().GetMajorReleaseRepository().Get(spModification.MoMrrecno);

            PdfPTable _pdfTableHeader = new PdfPTable(1);
            _pdfTableHeader.WidthPercentage = 100;
            _pdfTableHeader.SetWidths(new float[] { 100f });
            Font font1 = FontFactory.GetFont("verdena", 21.6f, Font.BOLD, new BaseColor(255, 255, 255));

            PdfPCell cell = new PdfPCell(new Phrase("Talman Modification Release Notes - "+ majorReleases.MrRelno, font1));
            cell.BackgroundColor = new BaseColor(67, 67, 67);
            cell.MinimumHeight = 38f;
            cell.PaddingLeft = 45;
            cell.PaddingTop = 5;
            _pdfTableHeader.AddCell(cell);

            _document.Add(_pdfTableHeader);

                   
        }       
        private void releseData(List<SpModification> releseNotes)
        {
            PdfPTable _pdfTableClassChanges = new PdfPTable(1);
            _pdfTableClassChanges.WidthPercentage = 100;
            _pdfTableClassChanges.SetWidths(new float[] { 100f });
            Font font1 = FontFactory.GetFont("verdena", 21.6f, Font.NORMAL, new BaseColor(72, 110, 145));
            Font font2 = FontFactory.GetFont("verdena", 18f, Font.BOLD, new BaseColor(72, 110, 145));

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
                PdfPCell cellClassChanges = new PdfPCell(new Phrase("Class Changes", font2));
                cellClassChanges.MinimumHeight = 38f;
                cellClassChanges.PaddingTop = 10;
                cellClassChanges.Border = 0;
                cellClassChanges.PaddingLeft = 40f;
                _pdfTableClassChanges.AddCell(cellClassChanges);
                _document.Add(_pdfTableClassChanges);

                releseNoteClassListData(classChangeList);

            }
            //if (dBChangeList != null && dBChangeList.Count > 0)
            //{
            //    PdfPCell cellClassChanges = new PdfPCell(new Phrase("Database Changes", font1));
            //    cellClassChanges.MinimumHeight = 38f;
            //    cellClassChanges.PaddingTop = 5;
            //    _pdfTableClassChanges.AddCell(cellClassChanges);
            //    _document.Add(_pdfTableClassChanges);

            //    releseNoteDbListData(dBChangeList);


            //}
            //if (progChangeList != null && progChangeList.Count > 0)
            //{
            //    PdfPCell cellClassChanges = new PdfPCell(new Phrase("Program Changes", font1));
            //    cellClassChanges.MinimumHeight = 38f;
            //    cellClassChanges.PaddingTop = 5;
            //    _pdfTableClassChanges.AddCell(cellClassChanges);
            //    _document.Add(_pdfTableClassChanges);

            //}



        }
        private void releseNoteClassListData(List<SpModification> Lists)
        {
            PdfPTable _pdfTableClass = new PdfPTable(6);
            _pdfTableClass.WidthPercentage = 95;
            _pdfTableClass.SetWidths(new float[] { 6f, 10f, 25f, 8f, 10f, 41f });
            Font font1 = FontFactory.GetFont("verdena", 12f, Font.BOLD, new BaseColor(255, 255, 255));

            PdfPCell cellModNo = new PdfPCell(new Phrase("Mod No", font1));
            cellModNo.MinimumHeight = 38f;
            cellModNo.PaddingTop = 5;
            cellModNo.PaddingLeft = 7f;
            cellModNo.BackgroundColor = new BaseColor(83, 83, 83);
            _pdfTableClass.AddCell(cellModNo);

            PdfPCell cellProgram = new PdfPCell(new Phrase("Program", font1));
            cellProgram.MinimumHeight = 38f;
            cellProgram.PaddingTop = 5;
            cellProgram.PaddingLeft = 7f;
            cellProgram.BackgroundColor = new BaseColor(83, 83, 83);
            _pdfTableClass.AddCell(cellProgram);

            PdfPCell cellName = new PdfPCell(new Phrase("Name", font1));
            cellName.MinimumHeight = 38f;
            cellName.PaddingTop = 5;
            cellName.PaddingLeft = 7f;
            cellName.BackgroundColor = new BaseColor(83, 83, 83);
            _pdfTableClass.AddCell(cellName);

            PdfPCell cellVersion = new PdfPCell(new Phrase("Version", font1));
            cellVersion.MinimumHeight = 38f;
            cellVersion.PaddingTop = 5;
            cellVersion.PaddingLeft = 7f;
            cellVersion.BackgroundColor = new BaseColor(83, 83, 83);
            _pdfTableClass.AddCell(cellVersion);

            PdfPCell cellCompleted = new PdfPCell(new Phrase("Completed", font1));
            cellCompleted.MinimumHeight = 38f;
            cellCompleted.PaddingTop = 5;
            cellCompleted.PaddingLeft = 7f;
            cellCompleted.BackgroundColor = new BaseColor(83, 83, 83);
            _pdfTableClass.AddCell(cellCompleted);

            PdfPCell cellNotes = new PdfPCell(new Phrase("Notes", font1));
            cellNotes.MinimumHeight = 38f;
            cellNotes.PaddingTop = 5;
            cellNotes.PaddingLeft = 7f;
            cellNotes.BackgroundColor = new BaseColor(83, 83, 83);
            _pdfTableClass.AddCell(cellNotes);

            _document.Add(_pdfTableClass);


            foreach (SpModification list in Lists)
            {

                PdfPTable _pdfTableClassData = new PdfPTable(6);
                _pdfTableClassData.WidthPercentage = 95;
                _pdfTableClassData.SetWidths(new float[] { 6f, 10f, 25f, 8f, 10f, 41f });
                Font fontTitle = FontFactory.GetFont("verdena", 12f, Font.NORMAL, new BaseColor(85, 85, 85));

                PdfPCell cellModNoData = new PdfPCell(new Phrase(list.MoNo ?? " ", fontTitle));
                //cellModNoData.MinimumHeight = 38f;
                //cellModNoData.PaddingTop = 5;
                //cellModNoData.PaddingLeft = 30f;
                //cellModNoData.BackgroundColor = new BaseColor(85, 85, 85);
                _pdfTableClassData.AddCell(cellModNoData);

                PdfPCell cellProgramData = new PdfPCell(new Phrase(list.program ?? " ", fontTitle));
                //cellProgramData.MinimumHeight = 38f;
                cellProgramData.PaddingLeft = 7;
                //cellProgramData.BackgroundColor = new BaseColor(85, 85, 85);
                _pdfTableClassData.AddCell(cellProgramData);

                PdfPCell cellNameData = new PdfPCell(new Phrase(list.RelNoteName ?? " ", fontTitle));
                //cellNameData.MinimumHeight = 38f;
                cellNameData.PaddingLeft = 7;
                //cellNameData.BackgroundColor = new BaseColor(248, 248, 248);
                _pdfTableClassData.AddCell(cellNameData);

                PdfPCell cellVersionData = new PdfPCell(new Phrase(list.MoVerscom ?? " ", fontTitle));
                //cellVersionData.MinimumHeight = 38f;
                cellVersionData.PaddingLeft = 7;
                //cellVersionData.BackgroundColor = new BaseColor(248, 248, 248);
                _pdfTableClassData.AddCell(cellVersionData);

                PdfPCell cellCompletedData = new PdfPCell(new Phrase(list.MoDatecom.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), fontTitle));
                //cellCompletedData.MinimumHeight = 38f;
                cellCompletedData.PaddingLeft = 7;
                //cellCompletedData.BackgroundColor = new BaseColor(248, 248, 248);
                _pdfTableClassData.AddCell(cellCompletedData);

                PdfPCell cellNotesData = new PdfPCell(new Phrase(list.MoRelinfo ?? " ", fontTitle));
                //cellNotesData.MinimumHeight = 38f;
                cellNotesData.PaddingLeft = 7;
                //cellNotesData.BackgroundColor = new BaseColor(248, 248, 248);
                _pdfTableClassData.AddCell(cellNotesData);

                _document.Add(_pdfTableClassData);
            }

        }

        //private void releseNoteDbListData(List<SpModification> Lists)
        //{
        //    PdfPTable _pdfTableClass = new PdfPTable(6);
        //    _pdfTableClass.WidthPercentage = 95;
        //    _pdfTableClass.SetWidths(new float[] { 6f, 10f, 25f, 8f, 10f, 41f });
        //    Font font1 = FontFactory.GetFont("verdena", 12f, Font.BOLD, new BaseColor(255, 255, 255));

        //    PdfPCell cellModNo = new PdfPCell(new Phrase("Mod No", font1));
        //    cellModNo.MinimumHeight = 38f;
        //    cellModNo.PaddingTop = 5;
        //    cellModNo.PaddingLeft = 7f;
        //    cellModNo.BackgroundColor = new BaseColor(83, 83, 83);
        //    _pdfTableClass.AddCell(cellModNo);

        //    PdfPCell cellProgram = new PdfPCell(new Phrase("Program", font1));
        //    cellProgram.MinimumHeight = 38f;
        //    cellProgram.PaddingTop = 5;
        //    cellProgram.PaddingLeft = 7f;
        //    cellProgram.BackgroundColor = new BaseColor(83, 83, 83);
        //    _pdfTableClass.AddCell(cellProgram);

        //    PdfPCell cellName = new PdfPCell(new Phrase("Name", font1));
        //    cellName.MinimumHeight = 38f;
        //    cellName.PaddingTop = 5;
        //    cellName.PaddingLeft = 7f;
        //    cellName.BackgroundColor = new BaseColor(83, 83, 83);
        //    _pdfTableClass.AddCell(cellName);

        //    PdfPCell cellVersion = new PdfPCell(new Phrase("Version", font1));
        //    cellVersion.MinimumHeight = 38f;
        //    cellVersion.PaddingTop = 5;
        //    cellVersion.PaddingLeft = 7f;
        //    cellVersion.BackgroundColor = new BaseColor(83, 83, 83);
        //    _pdfTableClass.AddCell(cellVersion);

        //    PdfPCell cellCompleted = new PdfPCell(new Phrase("Completed", font1));
        //    cellCompleted.MinimumHeight = 38f;
        //    cellCompleted.PaddingTop = 5;
        //    cellCompleted.PaddingLeft = 7f;
        //    cellCompleted.BackgroundColor = new BaseColor(83, 83, 83);
        //    _pdfTableClass.AddCell(cellCompleted);

        //    PdfPCell cellNotes = new PdfPCell(new Phrase("Notes", font1));
        //    cellNotes.MinimumHeight = 38f;
        //    cellNotes.PaddingTop = 5;
        //    cellNotes.PaddingLeft = 7f;
        //    cellNotes.BackgroundColor = new BaseColor(83, 83, 83);
        //    _pdfTableClass.AddCell(cellNotes);

        //    _document.Add(_pdfTableClass);


        //    foreach (SpModification list in Lists)
        //    {

        //        PdfPTable _pdfTableClassData = new PdfPTable(6);
        //        _pdfTableClassData.WidthPercentage = 95;
        //        _pdfTableClassData.SetWidths(new float[] { 6f, 10f, 25f, 8f, 10f, 41f });
        //        Font fontTitle = FontFactory.GetFont("verdena", 12f, Font.NORMAL, new BaseColor(85, 85, 85));

        //        PdfPCell cellModNoData = new PdfPCell(new Phrase(list.MoNo ?? " ", fontTitle));
        //        //cellModNoData.MinimumHeight = 38f;
        //        //cellModNoData.PaddingTop = 5;
        //        //cellModNoData.PaddingLeft = 30f;
        //        //cellModNoData.BackgroundColor = new BaseColor(85, 85, 85);
        //        _pdfTableClassData.AddCell(cellModNoData);

        //        PdfPCell cellProgramData = new PdfPCell(new Phrase(list.program ?? " ", fontTitle));
        //        //cellProgramData.MinimumHeight = 38f;
        //        cellProgramData.PaddingLeft = 7;
        //        //cellProgramData.BackgroundColor = new BaseColor(85, 85, 85);
        //        _pdfTableClassData.AddCell(cellProgramData);

        //        PdfPCell cellNameData = new PdfPCell(new Phrase(list.RelNoteName ?? " ", fontTitle));
        //        //cellNameData.MinimumHeight = 38f;
        //        cellNameData.PaddingLeft = 7;
        //        //cellNameData.BackgroundColor = new BaseColor(248, 248, 248);
        //        _pdfTableClassData.AddCell(cellNameData);

        //        PdfPCell cellVersionData = new PdfPCell(new Phrase(list.MoVerscom ?? " ", fontTitle));
        //        //cellVersionData.MinimumHeight = 38f;
        //        cellVersionData.PaddingLeft = 7;
        //        //cellVersionData.BackgroundColor = new BaseColor(248, 248, 248);
        //        _pdfTableClassData.AddCell(cellVersionData);

        //        PdfPCell cellCompletedData = new PdfPCell(new Phrase(list.MoDatecom.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), fontTitle));
        //        //cellCompletedData.MinimumHeight = 38f;
        //        cellCompletedData.PaddingLeft = 7;
        //        //cellCompletedData.BackgroundColor = new BaseColor(248, 248, 248);
        //        _pdfTableClassData.AddCell(cellCompletedData);

        //        PdfPCell cellNotesData = new PdfPCell(new Phrase(list.MoRelinfo ?? " ", fontTitle));
        //        //cellNotesData.MinimumHeight = 38f;
        //        cellNotesData.PaddingLeft = 7;
        //        //cellNotesData.BackgroundColor = new BaseColor(248, 248, 248);
        //        _pdfTableClassData.AddCell(cellNotesData);

        //        _document.Add(_pdfTableClassData);
        //    }

        //}
    }   
}
