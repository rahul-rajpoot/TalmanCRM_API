using System;
using System.Collections.Generic;
using System.IO;
using Business.Facade;
using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace BusinessTeir.ExportImport.Export.Invoicing
{
    public class QuotePrint1 : PdfPageEventHelper
    {
        private BusinessContext _btx;
        private localdbContext _ctx;
        private SignedInUserPrivilege _signedInUserPrivilege;

        public QuotePrint1(BusinessContext btx, localdbContext ctx, SignedInUserPrivilege signedInUserPrivilege)
        {
            this._btx = btx;
            this._ctx = ctx;
            this._signedInUserPrivilege = signedInUserPrivilege;
        }
        #region Declaration
        public Document _document;
        public PdfPTable _pdfTableDetails = new PdfPTable(2);
        public PdfPTable _PdfTableBody = new PdfPTable(5);
        public PdfPTable _PdfTableBody1 = new PdfPTable(1);
        public PdfPTable _headerTable = new PdfPTable(1);
        public PdfPCell _pdfPCell;

        public MemoryStream _memoryStream = new MemoryStream();
        #endregion
        public byte[] PrintQuote1(List<Quotation> quote)
        {
            #region
            _document = new Document(PageSize.A4, 68f, 50f, 30f, 30f);
            _document.SetPageSize(PageSize.A4);
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);
            _document.Open();
            int quoteStatus = quote.FirstOrDefault()?.Status ?? 0;

            //writer.PageEvent = new QuotationFooter(quoteStatus);

            _pdfTableDetails.WidthPercentage = 100;
            _PdfTableBody.WidthPercentage = 100;
            _headerTable.WidthPercentage = 100;

            _pdfTableDetails.SetWidths(new float[] { 7f, 93f });
            _PdfTableBody.SetWidths(new float[] {  20,20,20,20,20 });
            _headerTable.SetWidths(new float[] { 100 });

            #endregion
            foreach (Quotation quotation in quote)
            {

                this.headerDetails(quotation);
            }
            _document.Close();
            return _memoryStream.ToArray();
        }
         private void headerDetails(Quotation quote)
        {
            Font font1 = FontFactory.GetFont("verdena", 23, Font.BOLD, new BaseColor(31, 73, 125));
            Font font2 = FontFactory.GetFont("verdena", 24, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font3 = FontFactory.GetFont("verdena", 22, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font4 = FontFactory.GetFont("verdena", 9, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font5 = FontFactory.GetFont("verdena", 10, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font7 = FontFactory.GetFont("verdena", 15, Font.NORMAL, new BaseColor(31, 73, 125));
            Font font6 = FontFactory.GetFont("verdena", 10, Font.BOLD, new BaseColor(31, 73, 125));
            Font urlFont = FontFactory.GetFont("verdena", 10, Font.UNDERLINE, new BaseColor(31, 73, 125));

            SpClient client = _btx.GetClientManager().GetClientRepository().GetBySuRecno((int)quote.CuRecNo);

            SpContact contact = _btx.GetSpContactsManager().GetContactRepository().Get((int)quote.CuCtRecno);

            SpStaff staff = _btx.GetSpStaffManager().GetStaffRepository().Get((int)quote.CreatedBy);

            PdfPCell cellHeader = new PdfPCell(new Phrase("TEST ", font1));
            cellHeader.Border = 0;
            cellHeader.HorizontalAlignment = PdfPCell.ALIGN_CENTER;

            //cellHeader.PaddingTop = 135;
            _headerTable.AddCell(cellHeader);

            _document.Add(_headerTable);

            PdfPCell cellHeader1 = new PdfPCell(new Phrase("Cage", font3));
            //cellHeader1.Border = 0;
            //cellHeader1.PaddingTop = 135;
            _PdfTableBody.AddCell(cellHeader1);

            PdfPCell cellHeader2 = new PdfPCell(new Phrase("Contect", font3));
            //cellHeader2.Border = 0;
            //cellHeader1.PaddingTop = 135;
            _PdfTableBody.AddCell(cellHeader2);

            PdfPCell cellHeader3 = new PdfPCell(new Phrase("Code", font3));
            //cellHeader3.Border = 0;
            //cellHeader1.PaddingTop = 135;
            _PdfTableBody.AddCell(cellHeader3);

            PdfPCell cellHeader4 = new PdfPCell(new Phrase("Cost", font3));
            //cellHeader4.Border = 0;
            //cellHeader1.PaddingTop = 135;
            _PdfTableBody.AddCell(cellHeader4);

            PdfPCell cellHeader5 = new PdfPCell(new Phrase("Date", font3));
            //cellHeader5.Border = 0;
            //cellHeader1.PaddingTop = 135;
            _PdfTableBody.AddCell(cellHeader5);

            PdfPCell cellHeader6 = new PdfPCell(new Phrase("001 ", font7));
            _PdfTableBody.AddCell(cellHeader6);

            PdfPCell cellHeader7 = new PdfPCell(new Phrase("12345678", font7));
            _PdfTableBody.AddCell(cellHeader7);

            PdfPCell cellHeader8 = new PdfPCell(new Phrase("0101", font7));
            _PdfTableBody.AddCell(cellHeader8);

            PdfPCell cellHeader9= new PdfPCell(new Phrase("150", font7));
            _PdfTableBody.AddCell(cellHeader9);

            PdfPCell cellHeader10 = new PdfPCell(new Phrase("02/05/24", font7));
            _PdfTableBody.AddCell(cellHeader10);


            PdfPCell cellHeader11 = new PdfPCell(new Phrase("001 ", font7));
            _PdfTableBody.AddCell(cellHeader11);

            PdfPCell cellHeader12 = new PdfPCell(new Phrase("12345678", font7));
            _PdfTableBody.AddCell(cellHeader12);

            PdfPCell cellHeader13 = new PdfPCell(new Phrase("0101", font7));
            _PdfTableBody.AddCell(cellHeader13);

            PdfPCell cellHeader14 = new PdfPCell(new Phrase("150", font7));
            _PdfTableBody.AddCell(cellHeader14);

            PdfPCell cellHeader15 = new PdfPCell(new Phrase("02/05/24", font7));
            _PdfTableBody.AddCell(cellHeader15);

            PdfPCell cellHeader16 = new PdfPCell(new Phrase("001 ", font7));
            _PdfTableBody.AddCell(cellHeader16);

            PdfPCell cellHeader17 = new PdfPCell(new Phrase("12345678", font7));
            _PdfTableBody.AddCell(cellHeader17);

            PdfPCell cellHeader18 = new PdfPCell(new Phrase("0101", font7));
            _PdfTableBody.AddCell(cellHeader18);

            PdfPCell cellHeader19 = new PdfPCell(new Phrase("150", font7));
            _PdfTableBody.AddCell(cellHeader19);

            PdfPCell cellHeader20 = new PdfPCell(new Phrase("02/05/24", font7));
            _PdfTableBody.AddCell(cellHeader20);

            PdfPCell cellHeader21 = new PdfPCell(new Phrase("001 ", font7));
            _PdfTableBody.AddCell(cellHeader21);

            PdfPCell cellHeader22 = new PdfPCell(new Phrase("12345678", font7));
            _PdfTableBody.AddCell(cellHeader22);

            PdfPCell cellHeader23 = new PdfPCell(new Phrase("0101", font7));
            _PdfTableBody.AddCell(cellHeader23);

            PdfPCell cellHeader24 = new PdfPCell(new Phrase("150", font7));
            _PdfTableBody.AddCell(cellHeader24);

            PdfPCell cellHeader25 = new PdfPCell(new Phrase("02/05/24", font7));
            _PdfTableBody.AddCell(cellHeader25);

            _document.Add(_PdfTableBody);

            //_document.NewPage();
                      

        }       
    }
    }
