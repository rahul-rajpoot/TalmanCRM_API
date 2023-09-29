using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.IO;
using System.Text.RegularExpressions;
using Document = iTextSharp.text.Document;
using Paragraph = iTextSharp.text.Paragraph;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace DAOTier.Repository
{
    public class InvoiceRepository:PdfPageEventHelper
    {
        private localdbContext _ctx;

        public InvoiceRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        #region Declaration
        public int _totalColumn = 5;
        public int _totalMinutesColumn = 2;
        public int _totalMeetingColumn = 2;

        public Document _document;
        public PdfPTable _pdfTable = new PdfPTable(3);
        public PdfPTable _pdfItemTable = new PdfPTable(6);
        public PdfPTable _pdfItemTable1 = new PdfPTable(6);
        public PdfPTable _pdfPaymentTable = new PdfPTable(5);
        public PdfPTable _pdfSubtotalTable = new PdfPTable(3);
        public PdfPTable _pdfTotalTable = new PdfPTable(3);
        public PdfPTable _pdfCompAddressTable = new PdfPTable(2);
        public PdfPTable _pdfBankDetailTable = new PdfPTable(4);
        PdfPTable footerTbl = new PdfPTable(1);
        PdfPTable taxInvoiceTable = new PdfPTable(1);
        PdfPTable headerAddressTable = new PdfPTable(1);
        PdfPTable noticeTable = new PdfPTable(2);
        PdfPTable deleteTable = new PdfPTable(3);
        public PdfPTable _pdfAddressHeader = new PdfPTable(1);
        public PdfPTable _pdfFirstPgInfo = new PdfPTable(1);
        public PdfPTable _pdfFirstPgInfo1 = new PdfPTable(2);
        public PdfPTable _pdfFirstPgInfo2 = new PdfPTable(1);

        public MemoryStream _memoryStream = new MemoryStream();
        public InvoiceListEnvelope GetListEnvelope(InvoiceListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Invoice> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            
            foreach (Invoice invoice in list)
            {
                List<Invoiceitem> invoiceitem = this._ctx.Invoiceitems.Where(x => x.Invoicenumber == invoice.Invoicenumber).ToList();
                    invoice.invoiceItemList= invoiceitem;

                Site site = this._ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();
                if(site != null)
                {
                    invoice.namewithsite = site.companyWithSiteId;
                    invoice.creditTo = site.CreditTo;
                    invoice.leftTo = site.LeftTo;
                }
            }
            return new InvoiceListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Invoice> GetQueryCriterion(InvoiceListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<Invoice> query = this._ctx.Invoices;
            var predicate = PredicateBuilder.True<Invoice>();

            if (!String.IsNullOrEmpty(listHelper.Invoicenumber))
            {
                predicate = predicate.And(p => p.Invoicenumber.Equals(listHelper.Invoicenumber));
            }
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Equals(listHelper.SiteId));
            }
            if (listHelper.Status != null)
            {
                predicate = predicate.And(p => p.Status == listHelper.Status);
            }
            if (listHelper.Invoicedate != null)
            {
                predicate = predicate.And(p => p.Invoicedate >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.Invoicedate)) && p.Invoicedate <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.Invoicedate).AddDays(1)));
            }
            if (listHelper.Duedate != null)
            {
                predicate = predicate.And(p => p.Duedate >= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.Duedate)) && p.Duedate <= LocalDateTime.FromDateTime(DateTime.Parse(listHelper.Duedate).AddDays(1)));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Invoicenumber.StartsWith(listHelper.QuickSearch.ToUpper()) || p.SiteId.StartsWith(listHelper.QuickSearch.ToUpper()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Invoicedate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Invoice Get(string invoicenumber)
        {
            return this._ctx.Invoices.AsNoTracking().FirstOrDefault(x => x.Invoicenumber == invoicenumber);
        }

        public void Create(Invoice invoice)
        {
            this._ctx.Invoices.Add(invoice);
            this._ctx.SaveChanges();
        }

        public void Update(Invoice invoice)
        {
            this._ctx.Invoices.Update(invoice);
            this._ctx.SaveChanges();
        }

        public void DeleteSiteInvoice(string invoicenumber, int status)
        {
            string query = string.Format("UPDATE invoice SET status={1} WHERE invoicenumber='{0}'", invoicenumber, status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        public void UpdateInvoiceForPayment(Invoice invoice)
        {
            string query = string.Format("update invoice set paidamount={1}, status = {2} where invoicenumber='{0}'", invoice.Invoicenumber, invoice.Paidamount, invoice.Status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        private void SetAdvancedGridFilters(InvoiceListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "").Replace("(", "").Replace(")", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "siteId":
                        listHelper.SiteId = filter.value == "null" ? null : filter.value;
                        break;
                    case "invoiceNumber":
                        listHelper.Invoicenumber = filter.value == "null" ? null : filter.value;
                        break;
                    case "status":
                        if(filter.value == "PAID")
                        {
                            listHelper.Status = 1;
                        }
                        if (filter.value == "UNPAID")
                        {
                            listHelper.Status = 0;
                        }
                        if (filter.value == "DELETED")
                        {
                            listHelper.Status = 2;
                        }
                        break;
                    case "invoiceDate":
                        if(filter.value == "null") {
                            listHelper.Invoicedate = null;
                        }
                        if (filter.value != "null")
                        {
                            DateTime invIncomingDate = DateTime.Parse(filter.value);
                            var invParseDate = invIncomingDate.ToString("yyyy-MM-dd");
                            listHelper.Invoicedate = invParseDate;
                        }
                        break;
                    case "dueDate":
                        if (filter.value == "null")
                        {
                            listHelper.Duedate = null;
                        }
                        if (filter.value != "null")
                        {
                            DateTime dueIncomingDate = DateTime.Parse(filter.value);
                            var dueParseDate = dueIncomingDate.ToString("yyyy-MM-dd");
                            listHelper.Duedate = dueParseDate;
                        }
                        break;
                    default:
                        break;
                }
            }
        }
        public byte[] DownloadInvoiceCSVData(DateTime fromDate, DateTime toDate)
        {
            var datefrom1 = DateTime.Parse(fromDate.ToString("yyyy/MM/dd"));
            var datetoDate = DateTime.Parse(toDate.ToString("yyyy/MM/dd"));
            datetoDate=datetoDate.AddDays(1);
            var query = string.Format("SELECT * from invoice WHERE invoicedate>='{0}' AND invoicedate<='{1}' ", datefrom1.ToString("yyyy/MM/dd"), datetoDate.ToString("yyyy/MM/dd"));

            List<Invoice> invoiceList = this._ctx.Invoices.FromSqlRaw<Invoice>(query).ToList();

            using (var workbook = new XSSFWorkbook())
            {
                var sheet = workbook.CreateSheet();
                IRow rowHeader = sheet.GetRow(0) ?? sheet.CreateRow(0);

                ICell cellH = rowHeader.CreateCell(0);
                cellH.SetCellValue("Co./Last Name");

                ICell cellH1 = rowHeader.CreateCell(1);
                cellH1.SetCellValue("Addr 1 - Line 1");

                ICell cellH2 = rowHeader.CreateCell(2);
                cellH2.SetCellValue("- Line 2");

                ICell cellH3 = rowHeader.CreateCell(3);
                cellH3.SetCellValue("- Line 4");

                ICell cellH4 = rowHeader.CreateCell(4);
                cellH4.SetCellValue("Invoice #");

                ICell cellH5 = rowHeader.CreateCell(5);
                cellH5.SetCellValue("Date");

                ICell cellH6 = rowHeader.CreateCell(6);
                cellH6.SetCellValue(" Customer PO");

                ICell cellH7 = rowHeader.CreateCell(7);
                cellH7.SetCellValue("Delivery Status");

                ICell cellH8 = rowHeader.CreateCell(8);
                cellH8.SetCellValue("Item Number");

                ICell cellH9 = rowHeader.CreateCell(9);
                cellH9.SetCellValue("Quantity");

                ICell cellH10 = rowHeader.CreateCell(10);
                cellH10.SetCellValue(" Description");

                ICell cellH11 = rowHeader.CreateCell(11);
                cellH11.SetCellValue("Price");

                ICell cellH12 = rowHeader.CreateCell(12);
                cellH12.SetCellValue(" Inc-Tax Price");

                ICell cellH13 = rowHeader.CreateCell(13);
                cellH13.SetCellValue("Discount");

                ICell cellH14 = rowHeader.CreateCell(14);
                cellH14.SetCellValue("Total");

                ICell cellH15 = rowHeader.CreateCell(15);
                cellH15.SetCellValue("Inc-Tax Total");

                ICell cellH16 = rowHeader.CreateCell(16);
                cellH16.SetCellValue(" Journal Memo");

                ICell cellH17 = rowHeader.CreateCell(17);
                cellH17.SetCellValue("Tax Code");

                ICell cellH18 = rowHeader.CreateCell(18);
                cellH18.SetCellValue("GST Amount");

                ICell cellH19 = rowHeader.CreateCell(19);
                cellH19.SetCellValue("Card ID");

                ICell cellH20 = rowHeader.CreateCell(20);
                cellH20.SetCellValue(" Terms - Payment is Due");

                ICell cellH21 = rowHeader.CreateCell(21);
                cellH21.SetCellValue("           - Balance Due Days");

                int rowIndex = 1;
                if (invoiceList.Count > 0)
                {
                    foreach (Invoice invoice in invoiceList)
                    {
                        var site = this._ctx.Sites.FirstOrDefault(x => x.SiteId == invoice.SiteId);
                        List<Invoiceitem> invoiceitemList = this._ctx.Invoiceitems.Where(x => x.Invoicenumber == invoice.Invoicenumber).ToList();
                        foreach (Invoiceitem invoiceitem in invoiceitemList)
                        {
                            IRow row = sheet.GetRow(rowIndex) ?? sheet.CreateRow(rowIndex);

                            ICell cell0 = row.CreateCell(0);
                            cell0.SetCellValue(site.PracticeName == null ? "" : site.PracticeName);

                            ICell cell1 = row.CreateCell(1);
                            cell1.SetCellValue(site.AddressLine1 == null ? "" : site.AddressLine1);

                            ICell cell2 = row.CreateCell(2);
                            cell2.SetCellValue(site.City == null ? "" : site.City);

                            ICell cell3 = row.CreateCell(3);
                            cell3.SetCellValue(site.Postcode == null ? "" : site.Postcode);

                            ICell cell4 = row.CreateCell(4);
                            cell4.SetCellValue(invoice.Invoicenumber == null ? "" : invoice.Invoicenumber);
                            var date2 = DateTime.Parse(invoice.Invoicedate.ToString());
                            ICell cell5 = row.CreateCell(5);
                            cell5.SetCellValue(date2.ToString("dd/MM/yyyy"));

                            ICell cell6 = row.CreateCell(6);
                            cell6.SetCellValue("");

                            ICell cell7 = row.CreateCell(7);
                            cell7.SetCellValue("E");

                            if (invoiceitem != null)
                            {
                                ICell cell8 = row.CreateCell(8);
                                cell8.SetCellValue(invoiceitem.Itemcode == null ? " " : invoiceitem.Itemcode);

                                ICell cell9 = row.CreateCell(9);
                                cell9.SetCellValue(invoiceitem.Quantity.ToString());

                                ICell cell10 = row.CreateCell(10);
                                cell10.SetCellValue(invoiceitem.Itemdescription);

                                ICell cell11 = row.CreateCell(11);
                                cell11.SetCellValue(invoiceitem.Unitpriceextax.ToString());

                                var incTaxPrice = ((invoiceitem.Unitpriceextax * 10) / 100) + invoiceitem.Unitpriceextax;
                                ICell cell12 = row.CreateCell(12);
                                cell12.SetCellValue((Math.Round((double)incTaxPrice, 2).ToString()));
                                ICell cell13 = row.CreateCell(13);
                                cell13.SetCellValue("0");

                               // var Invoicetotalexgst = (invoiceitem.Quantity * invoiceitem.Unitpriceextax);
                                ICell cell14 = row.CreateCell(14);
                                cell14.SetCellValue((Math.Round((double)invoiceitem.Linetotalextax, 2).ToString()));

                                 var Invoicetotalinclgst = (invoiceitem.Quantity * incTaxPrice);
                                if (Invoicetotalinclgst != null)
                                {
                                    ICell cell15 = row.CreateCell(15);
                                    cell15.SetCellValue((Math.Round((double)Invoicetotalinclgst, 2).ToString()));
                                }
                                else
                                {
                                    ICell cell15 = row.CreateCell(15);
                                    cell15.SetCellValue("");
                                }

                                ICell cell16 = row.CreateCell(16);
                                cell16.SetCellValue(site.PracticeName);

                                ICell cell17 = row.CreateCell(17);
                                cell17.SetCellValue("GST");

                                var gstAmount = (Invoicetotalinclgst - invoiceitem.Linetotalextax);
                                if (gstAmount != null)
                                {
                                    ICell cell18 = row.CreateCell(18);
                                    cell18.SetCellValue((Math.Round((double)gstAmount, 2).ToString()));
                                }
                                else
                                {
                                    ICell cell18 = row.CreateCell(18);
                                    cell18.SetCellValue("");

                                }
                            }
                            else
                            {
                                ICell cell8 = row.CreateCell(8);
                                cell8.SetCellValue("");

                                ICell cell9 = row.CreateCell(9);
                                cell9.SetCellValue("");

                                ICell cell10 = row.CreateCell(10);
                                cell10.SetCellValue("");

                                ICell cell11 = row.CreateCell(11);
                                cell11.SetCellValue("");

                                ICell cell12 = row.CreateCell(12);
                                cell12.SetCellValue("");

                                ICell cell13 = row.CreateCell(13);
                                cell13.SetCellValue("0");

                                ICell cell14 = row.CreateCell(14);
                                cell14.SetCellValue("");

                                ICell cell15 = row.CreateCell(15);
                                cell15.SetCellValue(" ");

                                ICell cell16 = row.CreateCell(16);
                                cell16.SetCellValue(site.PracticeName);

                                ICell cell17 = row.CreateCell(17);
                                cell17.SetCellValue("GST");

                                ICell cell18 = row.CreateCell(18);
                                cell18.SetCellValue("");

                            }

                            ICell cell19 = row.CreateCell(19);
                            cell19.SetCellValue(invoice.SiteId);

                            ICell cell20 = row.CreateCell(20);
                            cell20.SetCellValue("2");

                            ICell cell21 = row.CreateCell(21);
                            cell21.SetCellValue("7");

                            rowIndex++;
                        }
                        rowIndex=rowIndex+1;
                    }

                }
                using (var memoryStream = new MemoryStream())
                {
                    workbook.Write(memoryStream);
                    return memoryStream.ToArray();
                }
            }
        }

        #endregion
        public byte[] GetInvoiceEmailAttachment(string data)
        {
            #region
            _document = new Document(iTextSharp.text.PageSize.A4, 20f, 20f, 20f, 20f);
            _document.SetPageSize(iTextSharp.text.PageSize.A4);
            PdfPCell _pdfMinutesPCell = new PdfPCell(new Phrase("red cell"));
            _pdfMinutesPCell.BackgroundColor = BaseColor.Red;
            PdfWriter writer = PdfWriter.GetInstance(_document, _memoryStream);

            _document.Open();
            _pdfTable.WidthPercentage = 100;
            _pdfItemTable.WidthPercentage = 100;
            _pdfItemTable1.WidthPercentage = 100;
            _pdfPaymentTable.WidthPercentage = 100;
            _pdfSubtotalTable.WidthPercentage = 100;
            _pdfTotalTable.WidthPercentage = 100;
            noticeTable.WidthPercentage = 100;
            _pdfCompAddressTable.WidthPercentage = 100;
            _pdfBankDetailTable.WidthPercentage = 100;
            _pdfAddressHeader.WidthPercentage = 100;
            _pdfFirstPgInfo.WidthPercentage = 100;
            _pdfFirstPgInfo1.WidthPercentage = 100;
            _pdfFirstPgInfo2.WidthPercentage = 100;

            _pdfCompAddressTable.TotalWidth = 556;
            _pdfFirstPgInfo.TotalWidth = 556;
            _pdfFirstPgInfo1.TotalWidth = 556;
            _pdfFirstPgInfo2.TotalWidth = 556;
            _pdfAddressHeader.TotalWidth = 556;
            _pdfBankDetailTable.TotalWidth = 556;
            _pdfSubtotalTable.TotalWidth = 550;
            _pdfPaymentTable.TotalWidth = 550;
            noticeTable.TotalWidth = 550;
            _pdfTotalTable.TotalWidth = 550;
            _pdfItemTable.TotalWidth = 560;
            _pdfItemTable1.TotalWidth = 560;
            taxInvoiceTable.TotalWidth = 511;
            _pdfTable.TotalWidth = 560;
            headerAddressTable.TotalWidth = 560;
            deleteTable.TotalWidth = 560;

            _pdfTable.SetWidths(new float[] { 50f, 8f, 17f });
            _pdfItemTable.SetWidths(new float[] { 1f, 50f, 10f, 13f, 10f, 12f });
            _pdfItemTable1.SetWidths(new float[] { 4f, 51f, 6f, 13f, 10f, 12f });
            _pdfPaymentTable.SetWidths(new float[] { 23f, 72f, 1f, 22f, 22f });
            _pdfSubtotalTable.SetWidths(new float[] { 67f, 31.5f, 22f });
            _pdfTotalTable.SetWidths(new float[] { 67f, 31.5f, 22f });
            _pdfCompAddressTable.SetWidths(new float[] { 49.5f, 50.5f });
            _pdfBankDetailTable.SetWidths(new float[] { 49.5f, 16.5f, 26f, 8f });
            taxInvoiceTable.SetWidths(new float[] { 100 });
            headerAddressTable.SetWidths(new float[] { 100 });
            deleteTable.SetWidths(new float[] { 40, 20, 40 });
            noticeTable.SetWidths(new float[] { 98, 2 });
            _pdfAddressHeader.SetWidths(new float[] { 100 });
            _pdfFirstPgInfo.SetWidths(new float[] { 100 });
            _pdfFirstPgInfo1.SetWidths(new float[] { 35, 50 });
            _pdfFirstPgInfo2.SetWidths(new float[] { 100 });

            try
            {
                string path = null;
                string filePath = "C:/inetpub/wwwroot/Mediflex_Template/ABOUT.BMP";
                path = filePath;
                string imgCombine = System.IO.Path.Combine(filePath);
                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imgCombine);
                img.SetAbsolutePosition(61, 708);
                _document.Add(img);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An Exception has occurred : {0}", ex.Message);
            }

            #endregion
            this.firstPage(data, writer);
            this.HeaderAddress(data, writer);
            this.ReportAction(data, writer);
            this.ReportItems(data, writer);
            this.InvoiceAmount(data, writer);
            this.InvoiceAddress(data, writer);
            _document.Close();
            return _memoryStream.ToArray();
        }

        public void firstPage(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 9f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Cambria", 12, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(94, 94, 94));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Cambria", 12, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(94, 94, 94));
            iTextSharp.text.Font myFont3 = FontFactory.GetFont("Cambria", 12, iTextSharp.text.Font.UNDERLINE | iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 255));

            PdfPCell cellAddressLine1 = new PdfPCell(new Phrase("Ozdocs International Pty Ltd\nABN: 89 095 021 622\nUnit 4, 7 Packard Ave\nCastle Hill NSW 2154\nT: +61 2 9899 2000\nF: +61 2 8212 5856\nE: accounts@ozdocs.com.au", myFont));
            cellAddressLine1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellAddressLine1.Border = 0;
            _pdfAddressHeader.AddCell(cellAddressLine1);

            PdfPCell cellAddressLine2 = new PdfPCell(new Phrase("Dear Customers,", myFont1));
            cellAddressLine2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine2.BorderWidth = 0;
            _pdfFirstPgInfo.AddCell(cellAddressLine2);

            PdfPCell cellAddressLine3 = new PdfPCell(new Phrase("Ozdocs International Pty Ltd is now the owner of Mediflex software.", myFont1));
            cellAddressLine3.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine3.BorderWidth = 0;
            cellAddressLine3.PaddingTop = 17;
            _pdfFirstPgInfo.AddCell(cellAddressLine3);

            PdfPCell cellAddressLine4 = new PdfPCell(new Phrase("Please send your payment to below bank details.", myFont1));
            cellAddressLine4.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine4.BorderWidth = 0;
            cellAddressLine4.PaddingTop = 23;
            _pdfFirstPgInfo.AddCell(cellAddressLine4);

            PdfPCell cellAddressLine5 = new PdfPCell(new Phrase("Account Name: OZDOCS INTERNATIONAL PTY LTD", myFont2));
            cellAddressLine5.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine5.BorderWidth = 0;
            cellAddressLine5.PaddingTop = 22;
            _pdfFirstPgInfo.AddCell(cellAddressLine5);

            PdfPCell cellAddressLine6 = new PdfPCell(new Phrase("Bank: National Australia Bank Limited", myFont2));
            cellAddressLine6.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine6.BorderWidth = 0;
            cellAddressLine6.PaddingTop = 20;
            _pdfFirstPgInfo.AddCell(cellAddressLine6);

            PdfPCell cellAddressLine7 = new PdfPCell(new Phrase("BSB: 082-167", myFont2));
            cellAddressLine7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine7.BorderWidth = 0;
            cellAddressLine7.PaddingTop = 20;
            _pdfFirstPgInfo.AddCell(cellAddressLine7);

            PdfPCell cellAddressLine8 = new PdfPCell(new Phrase("Account No: 55 844 0806", myFont2));
            cellAddressLine8.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine8.BorderWidth = 0;
            cellAddressLine8.PaddingTop = 21;
            _pdfFirstPgInfo.AddCell(cellAddressLine8);

            PdfPCell cellAddressLine9 = new PdfPCell(new Phrase("Please send remittance advice to email", myFont2));
            cellAddressLine9.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine9.BorderWidth = 0;
            cellAddressLine9.PaddingTop = 21;
            _pdfFirstPgInfo1.AddCell(cellAddressLine9);

            PdfPCell cellAddressLine11 = new PdfPCell(new Phrase("accounts@ozdocs.com.au", myFont3));
            cellAddressLine11.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine11.BorderWidth = 0;
            cellAddressLine11.PaddingTop = 21;
            _pdfFirstPgInfo1.AddCell(cellAddressLine11);

            PdfPCell cellAddressLine10 = new PdfPCell(new Phrase("Thank you!", myFont1));
            cellAddressLine10.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellAddressLine10.BorderWidth = 0;
            cellAddressLine10.PaddingTop = 21;
            _pdfFirstPgInfo2.AddCell(cellAddressLine10);

            _pdfAddressHeader.WriteSelectedRows(0, -1, -36, 782.5f, writer.DirectContent);
            _pdfFirstPgInfo.WriteSelectedRows(0, -1, 57, 645.5f, writer.DirectContent);
            _pdfFirstPgInfo1.WriteSelectedRows(0, -1, 57, 422.5f, writer.DirectContent);
            _pdfFirstPgInfo2.WriteSelectedRows(0, -1, 57, 385.5f, writer.DirectContent);
        }
        public void HeaderAddress(string invoicenumber, PdfWriter writer)
        {
            _document.NewPage();

            // Draw the border
            PdfContentByte content = writer.DirectContent;
            content.SetLineWidth(0.3f);
            content.SetRgbColorStroke(0, 0, 0); // Black color              
            content.Rectangle(29f, 347, PageSize.A4.Width - 58f, PageSize.A4.Height - 653); // First Rectangle
            content.Rectangle(29f, 230f, PageSize.A4.Width - 58f, PageSize.A4.Height - 731.5f); //Second border
            content.Rectangle(29f, 51f, PageSize.A4.Width - 58f, PageSize.A4.Height - 724f);//Bottom border
            //content.Rectangle(29f, 20f, PageSize.A4.Width - 58f, PageSize.A4.Height - 755f);//Bottom border

            content.Stroke();

            writer.PageEvent = new Footer();

            string path = null;
            string filePath = "C:/inetpub/wwwroot/Mediflex_Template/mediflexlogo.bmp";
            path = filePath;
            string imgCombine = System.IO.Path.Combine(filePath);
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imgCombine);
            img.SetAbsolutePosition(263, 718);
            _document.Add(img);

            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 9f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 10.5f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial", 9f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(255, 0, 0));

            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();
            EntityModel.Models.Site site = _ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();
            if (site != null)
            {
                Sitecontactdetail sitecontactdetail = _ctx.Sitecontactdetails.Where(x => x.SiteId == site.SiteId && x.Isprimarycontact == true).FirstOrDefault();
                if (sitecontactdetail != null)
                {
                    PdfPCell cellTest5 = new PdfPCell(new Phrase("      Attn:    " + sitecontactdetail.FirstName + " " + sitecontactdetail.LastName, myFont1));
                    cellTest5.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                    cellTest5.BorderWidth = 0;
                    cellTest5.PaddingBottom = 10;
                    headerAddressTable.AddCell(cellTest5);
                }
            }
            PdfPCell cellTest6 = new PdfPCell(new Phrase("       " + site.Company, myFont));
            cellTest6.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest6.BorderWidth = 0;
            cellTest6.FixedHeight = 13;
            headerAddressTable.AddCell(cellTest6);

            PdfPCell cellTest7 = new PdfPCell(new Phrase("       " + invoice.BillBuildingname, myFont));
            cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest7.BorderWidth = 0;
            cellTest7.FixedHeight = 13;
            headerAddressTable.AddCell(cellTest7);

            PdfPCell cellTest8 = new PdfPCell(new Phrase("       " + invoice.BillCity + " " + invoice.BillState + " " + invoice.BillPostcode, myFont));
            cellTest8.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest8.BorderWidth = 0;
            cellTest8.FixedHeight = 13;
            headerAddressTable.AddCell(cellTest8);

            if (invoice.Status == 2)
            {

                PdfPCell cellBlank = new PdfPCell(new Phrase(" ", myFont));
                cellBlank.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellBlank.BorderWidth = 0;
                deleteTable.AddCell(cellBlank);

                PdfPCell cellDelete = new PdfPCell(new Phrase("DELETED", myFont2));
                cellDelete.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellDelete.BorderColor = new BaseColor(255, 0, 0);
                deleteTable.AddCell(cellDelete);

                PdfPCell cellBlank2 = new PdfPCell(new Phrase("  ", myFont));
                cellBlank2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellBlank2.BorderWidth = 0;
                deleteTable.AddCell(cellBlank2);
            }

            headerAddressTable.WriteSelectedRows(0, -1, 19, 699.5f, writer.DirectContent);
            deleteTable.WriteSelectedRows(0, -1, 19, 621f, writer.DirectContent);

        }
        public void ReportAction(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 10.5f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial-Bold", 18f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));

            PdfPCell cell = new PdfPCell();
            cell.AddElement(_pdfTable);
            cell.BorderWidthBottom = 10f;
            cell.BorderWidthLeft = 1f;
            cell.BorderWidthTop = 1f;
            cell.BorderWidthRight = 1f;

            PdfPCell taxcell = new PdfPCell(new Phrase("TAX INVOICE          ", myFont1));
            taxcell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            taxcell.MinimumHeight = 30f;
            taxcell.BorderWidth = 0;
            taxInvoiceTable.AddCell(taxcell);
            taxInvoiceTable.WriteSelectedRows(0, -1, 22.5f, 606.6f, writer.DirectContent);

            PdfPCell cellTest3 = new PdfPCell(new Phrase(" ", myFont));
            PdfPCell cellTest1 = new PdfPCell(new Phrase("\nDate", myFont));
            PdfPCell cellTest2 = new PdfPCell(new Phrase("\nInvoice No", myFont));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest2.HorizontalAlignment = PdfPCell.ALIGN_CENTER;

            cellTest3.BorderWidth = 0;
            cellTest1.BorderWidth = 0;
            cellTest2.BorderWidth = 0;
            cellTest3.MinimumHeight = 15;
            cellTest1.MinimumHeight = 15;
            cellTest2.MinimumHeight = 15;
            _pdfTable.AddCell(cellTest3);
            _pdfTable.AddCell(cellTest1);
            _pdfTable.AddCell(cellTest2);
            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();

            if (invoice != null)
            {
                PdfPCell cellTest6 = new PdfPCell(new Phrase(" ", myFont));
                cellTest6.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest6.MinimumHeight = 30f;
                cellTest6.BorderWidth = 0;
                _pdfTable.AddCell(cellTest6);

                PdfPCell cellTest7 = new PdfPCell(new Phrase(invoice.Invoicedate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), myFont));
                cellTest7.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest7.PaddingTop = 6;
                cellTest7.BorderWidth = 0;
                _pdfTable.AddCell(cellTest7);

                PdfPCell cellTest8 = new PdfPCell(new Phrase(invoice.Invoicenumber, myFont));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest8.BorderWidth = 0;
                cellTest8.PaddingTop = 6;
                _pdfTable.AddCell(cellTest8);
            }
            _pdfTable.WriteSelectedRows(0, -1, 20, 585.5f, writer.DirectContent);
        }

        public void ReportItems(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont3 = FontFactory.GetFont("Arial", 8.3f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));

            PdfPCell cell1 = new PdfPCell(new Phrase(" ", myFont1));
            PdfPCell cellTest1 = new PdfPCell(new Phrase("        Description", myFont1));
            PdfPCell cellTest2 = new PdfPCell(new Phrase("Quantity", myFont1));
            PdfPCell cellTest3 = new PdfPCell(new Phrase("     Unit Price ", myFont2));
            PdfPCell cellTest0 = new PdfPCell(new Phrase("    Amount ", myFont2));
            PdfPCell cellTest4 = new PdfPCell(new Phrase("  GST Amt", myFont2));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest2.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest3.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest0.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest4.HorizontalAlignment = PdfPCell.ALIGN_LEFT;

            cellTest1.PaddingTop = 10;
            cellTest2.PaddingTop = 10;
            cellTest3.PaddingTop = 10;
            cellTest0.PaddingTop = 10;
            cellTest4.PaddingTop = 10;

            cellTest1.BorderWidth = 0;
            cellTest2.BorderWidth = 0;
            cellTest3.BorderWidth = 0;
            cellTest0.BorderWidth = 0;
            cellTest4.BorderWidth = 0;
            cell1.BorderWidth = 0;

            _pdfItemTable.AddCell(cell1);
            _pdfItemTable.AddCell(cellTest1);
            _pdfItemTable.AddCell(cellTest2);
            _pdfItemTable.AddCell(cellTest3);
            _pdfItemTable.AddCell(cellTest0);
            _pdfItemTable.AddCell(cellTest4);
            List<Invoiceitem> invoiceitems = _ctx.Invoiceitems.Where(x => x.Invoicenumber == invoicenumber).ToList();

            foreach (Invoiceitem invoiceitem in invoiceitems)
            {
                Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();
                EntityModel.Models.Site site = _ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();
                EntityModel.Models.SmsSummary smsSummary = _ctx.SmsSummaries.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();
                EntityModel.Models.OnlineBooking onlineBooking = _ctx.OnlineBookings.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();


                PdfPCell cellBlank = new PdfPCell(new Phrase(" ", myFont3));
                cellBlank.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellBlank.BorderWidth = 0;
                _pdfItemTable1.AddCell(cellBlank);

                if (invoiceitem.Itemcode == "70" && invoice.Status == 1)
                {
                    if (site.ClinicalSubscriptionExpiry != null)
                    {
                        var date1 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString()).AddYears(-1);
                        var date2 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString());

                        PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest7.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest7);
                    }
                    else
                    {
                        //var date1 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString()).AddYears(-1);
                        //var date2 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString());

                        PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest7.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest7);
                    }

                }
                if (invoiceitem.Itemcode == "70" && invoice.Status == 0)
                {
                    if (site.ClinicalSubscriptionExpiry != null)
                    {
                        var date1 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString()).AddYears(1);
                        var date2 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString());

                        PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest7.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest7);
                    }
                    else
                    {
                        //var date1 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString()).AddYears(1);
                        //var date2 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString());

                        PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest7.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest7);
                    }
                }
                if (invoiceitem.Itemcode == "70" && invoice.Status == 2)
                {
                    if (site.ClinicalSubscriptionExpiry != null)
                    {
                        var date1 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString()).AddYears(1);
                        var date2 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString());

                        PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest7.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest7);
                    }
                    else
                    {
                        //var date1 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString()).AddYears(1);
                        //var date2 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString());

                        PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest7.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest7);

                    }
                }


                if (invoiceitem.Itemcode == "64" && invoice.Status == 1)
                {
                    var date1 = DateTime.Parse(site.BillingMaintenanceExpiry.ToString()).AddYears(-1);
                    var date2 = DateTime.Parse(site.BillingMaintenanceExpiry.ToString());
                    PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                    cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                    cellTest7.BorderWidth = 0;
                    _pdfItemTable1.AddCell(cellTest7);
                }
                if (invoiceitem.Itemcode == "64" && invoice.Status == 0)
                {
                    var date1 = DateTime.Parse(site.BillingMaintenanceExpiry.ToString()).AddYears(1);
                    var date2 = DateTime.Parse(site.BillingMaintenanceExpiry.ToString());
                    PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                    cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                    cellTest7.BorderWidth = 0;
                    _pdfItemTable1.AddCell(cellTest7);
                }
                if (invoiceitem.Itemcode == "64" && invoice.Status == 2)
                {
                    var date1 = DateTime.Parse(site.BillingMaintenanceExpiry.ToString()).AddYears(1);
                    var date2 = DateTime.Parse(site.BillingMaintenanceExpiry.ToString());
                    PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                    cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                    cellTest7.BorderWidth = 0;
                    _pdfItemTable1.AddCell(cellTest7);
                }

                if (invoiceitem.Itemcode == "80")
                {
                    if (smsSummary != null)
                    {
                        var date1 = DateTime.Parse(smsSummary.BillingMonth.ToString());
                        PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest7.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest7);
                    }
                    else
                    {
                        //var date1 = DateTime.Parse(smsSummary.BillingMonth.ToString());
                        PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest7.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest7);
                    }
                }
                if (invoiceitem.Itemcode == "81")
                {
                    if (onlineBooking != null)
                    {

                        var date1 = DateTime.Parse(onlineBooking.BillingMonth.ToString());
                        PdfPCell cellTest1002 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest1002.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest1002.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest1002);
                    }
                    else
                    {
                        //var date1 = DateTime.Parse(onlineBooking.BillingMonth.ToString());
                        PdfPCell cellTest1002 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                        cellTest1002.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                        cellTest1002.BorderWidth = 0;
                        _pdfItemTable1.AddCell(cellTest1002);
                    }
                }

                if (invoiceitem.Itemcode != "70" && invoiceitem.Itemcode != "64" && invoiceitem.Itemcode != "80" && invoiceitem.Itemcode != "81")
                {
                    PdfPCell cellTest7 = new PdfPCell(new Phrase("" + invoiceitem.Itemdescription, myFont3));
                    cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                    cellTest7.BorderWidth = 0;
                    _pdfItemTable1.AddCell(cellTest7);
                }
                PdfPCell cellTest851 = new PdfPCell(new Phrase("  " + invoiceitem.Quantity.ToString(), myFont3));
                cellTest851.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest851.BorderWidth = 0;
                _pdfItemTable1.AddCell(cellTest851);

                decimal? unitPrice = 0;
                unitPrice = Convert.ToDecimal(string.Format("{0:0.00}", invoiceitem.Unitpriceextax));
                PdfPCell cellTest9 = new PdfPCell(new Phrase("          $" + unitPrice, myFont3));
                cellTest9.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest9.BorderWidth = 0;
                _pdfItemTable1.AddCell(cellTest9);

                decimal? totalAmt = 0;
                PdfPCell cellTest100 = new PdfPCell(new Phrase("    $" + invoiceitem.Linetotalextax, myFont3));
                cellTest100.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest100.BorderWidth = 0;
                _pdfItemTable1.AddCell(cellTest100);

                decimal? gstAmt = 0;
                var totalGst = invoiceitem.Linetotalextax * 10 / 100;
                gstAmt = Convert.ToDecimal(string.Format("{0:0.00}", totalGst));
                PdfPCell cellTest101 = new PdfPCell(new Phrase("$" + gstAmt, myFont3));
                cellTest101.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
                cellTest101.BorderWidth = 0;
                _pdfItemTable1.AddCell(cellTest101);
            }
            _pdfItemTable.WriteSelectedRows(0, -1, 19, 536, writer.DirectContent);
            _pdfItemTable1.WriteSelectedRows(0, -1, 19, 505, writer.DirectContent);
        }
        public void InvoiceAmount(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial", 10.5f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont3 = FontFactory.GetFont("TimesNewRomanPS-BoldMT", 11f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont5 = FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont4 = FontFactory.GetFont("TimesNewRomanPS-BoldMT", 12, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));

            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();

            PdfPCell cellTest6 = new PdfPCell(new Phrase(" "));
            cellTest6.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest6.BorderWidth = 0;
            _pdfSubtotalTable.AddCell(cellTest6);

            PdfPCell cellTest7 = new PdfPCell(new Phrase(" Subtotal (ex GST)", myFont1));
            cellTest7.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest7.BorderColor = BaseColor.Black;
            cellTest7.BorderWidth = 0;
            _pdfSubtotalTable.AddCell(cellTest7);
            if (invoice.Invoicetotalexgst != null)
            {
                decimal? subTotal = 0;
                subTotal = Convert.ToDecimal(string.Format("{0:0.00}", invoice.Invoicetotalexgst));
                PdfPCell cellTest8 = new PdfPCell(new Phrase("$" + subTotal + " ", myFont1));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest8.BorderColor = BaseColor.Black;
                cellTest8.BorderWidth = 0;
                _pdfSubtotalTable.AddCell(cellTest8);
            }
            else
            {
                PdfPCell cellTest8 = new PdfPCell(new Phrase(" ", myFont1));
                cellTest8.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                cellTest8.BorderColor = BaseColor.Black;
                cellTest8.BorderWidth = 0;
                _pdfSubtotalTable.AddCell(cellTest8);
            }
            PdfPCell cellTest1 = new PdfPCell(new Phrase("  Due Date: ", myFont2));
            cellTest1.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest1.BorderWidth = 0;
            _pdfPaymentTable.AddCell(cellTest1);
            if (invoice != null)
            {
                PdfPCell cellTest2 = new PdfPCell(new Phrase(invoice.Duedate.ToString("    dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat), myFont2));
                cellTest2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest2.BorderColor = BaseColor.Black;
                cellTest2.BorderWidth = 0;
                _pdfPaymentTable.AddCell(cellTest2);
            }
            else
            {
                PdfPCell cellTest2 = new PdfPCell(new Phrase(" ", myFont2));
                cellTest2.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest2.BorderColor = BaseColor.Black;
                cellTest2.BorderWidth = 0;
                _pdfPaymentTable.AddCell(cellTest2);
            }
            PdfPCell cellTest5 = new PdfPCell(new Phrase("  ", myFont2));
            cellTest5.BorderWidth = 0;
            cellTest5.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            _pdfPaymentTable.AddCell(cellTest5);

            PdfPCell cellTest3 = new PdfPCell(new Phrase("              GST ", myFont1));
            cellTest3.BorderWidth = 0;
            cellTest3.HorizontalAlignment = PdfPCell.ALIGN_CENTER;
            cellTest3.PaddingTop = 16;
            _pdfPaymentTable.AddCell(cellTest3);

            decimal? gst = 0;
            gst = Convert.ToDecimal(string.Format("{0:0.00}", invoice.Invoicegst));
            PdfPCell cellTest4 = new PdfPCell(new Phrase("$" + gst + "  ", myFont1));
            cellTest4.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest4.BorderWidth = 0;
            cellTest4.PaddingTop = 16;
            _pdfPaymentTable.AddCell(cellTest4);

            PdfPCell cellTest9 = new PdfPCell(new Phrase("            Thanks for your payment ", myFont3));
            cellTest9.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest9.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest9);

            PdfPCell cellTest10 = new PdfPCell(new Phrase(" Total inc GST", myFont5));
            cellTest10.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest10.PaddingTop = 10f;
            cellTest10.BorderColor = BaseColor.Black;
            cellTest10.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest10);

            decimal? totalIncludeGst = 0;
            totalIncludeGst = Convert.ToDecimal(string.Format("{0:0.00}", invoice.Invoicetotalinclgst));
            PdfPCell cellTest11 = new PdfPCell(new Phrase("$" + totalIncludeGst + "  ", myFont5));
            cellTest11.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest11.PaddingTop = 10f;
            cellTest11.BorderColor = BaseColor.Black;
            cellTest11.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest11);

            PdfPCell cellTest12 = new PdfPCell(new Phrase(" "));
            cellTest12.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest12.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest12);

            PdfPCell cellTest13 = new PdfPCell(new Phrase(" Payments/Credits", myFont5));
            cellTest13.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest13.PaddingTop = 8f;
            cellTest13.BorderColor = BaseColor.Black;
            cellTest13.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest13);

            decimal? paymentCredit = 0;
            paymentCredit = Convert.ToDecimal(string.Format("{0:0.00}", invoice.Paidamount));
            PdfPCell cellTest14 = new PdfPCell(new Phrase("$" + paymentCredit + "  ", myFont1));
            cellTest14.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest14.PaddingTop = 8f;
            cellTest14.BorderColor = BaseColor.Black;
            cellTest14.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest14);

            PdfPCell cellTest15 = new PdfPCell(new Phrase(" ", myFont2));
            cellTest15.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest15.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest15);

            PdfPCell cellTest16 = new PdfPCell(new Phrase(" Balance Due", myFont2));
            cellTest16.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest16.PaddingTop = 8f;
            cellTest16.BorderColor = BaseColor.Black;
            cellTest16.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest16);

            decimal? balDue = 0;
            var balanceDue = invoice.Invoicetotalinclgst - invoice.Paidamount;
            balDue = Convert.ToDecimal(string.Format("{0:0.00}", balanceDue));
            PdfPCell cellTest17 = new PdfPCell(new Phrase("$ " + balDue, myFont2));
            cellTest17.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
            cellTest17.PaddingTop = 8f;
            cellTest17.BorderColor = BaseColor.Black;
            cellTest17.BorderWidth = 0;
            _pdfTotalTable.AddCell(cellTest17);

            PdfPCell cellTest18 = new PdfPCell(new Phrase("PLEASE DO NOT PAY TO THE OLD MEDIFLEX PTY LTD BANK ACCOUNT", myFont4));
            cellTest18.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest18.BackgroundColor = new BaseColor(244, 249, 36);
            cellTest18.BorderWidth = 0;
            noticeTable.AddCell(cellTest18);

            PdfPCell cell18 = new PdfPCell(new Phrase(" ", myFont4));
            cell18.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cell18.BorderWidth = 0;
            noticeTable.AddCell(cell18);

            PdfPCell cellTest19 = new PdfPCell(new Phrase("Please send payment to below bank account of Ozdocs International Pty Ltd", myFont4));
            cellTest19.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest19.BackgroundColor = new BaseColor(244, 249, 36);
            cellTest19.BorderWidth = 0;
            cellTest19.PaddingBottom = 6;
            noticeTable.AddCell(cellTest19);

            PdfPCell cell19 = new PdfPCell(new Phrase(" ", myFont4));
            cell19.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cell19.BorderWidth = 0;
            cell19.PaddingBottom = 6;
            noticeTable.AddCell(cell19);

            _pdfSubtotalTable.WriteSelectedRows(0, -1, 2, 337f, writer.DirectContent);
            _pdfPaymentTable.WriteSelectedRows(0, -1, 2, 328.5f, writer.DirectContent);
            _pdfTotalTable.WriteSelectedRows(0, -1, 2, 305.5f, writer.DirectContent);
            noticeTable.WriteSelectedRows(0, -1, 28.5f, 215.7f, writer.DirectContent);
        }
        public void InvoiceAddress(string invoicenumber, PdfWriter writer)
        {
            iTextSharp.text.Font myFont = FontFactory.GetFont("Arial", 10.5f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 9f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(38, 54, 78));
            iTextSharp.text.Font myFont2 = FontFactory.GetFont("Arial", 8.7f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont3 = FontFactory.GetFont("Arial", 9.8f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont4 = FontFactory.GetFont("Arial", 8.3f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));
            iTextSharp.text.Font myFont5 = FontFactory.GetFont("Arial", 9f, iTextSharp.text.Font.BOLD, new iTextSharp.text.BaseColor(0, 0, 0));

            iTextSharp.text.Rectangle rectangle = new iTextSharp.text.Rectangle(10, 10, 100, 15);

            Invoice invoice = _ctx.Invoices.Where(x => x.Invoicenumber == invoicenumber).FirstOrDefault();
            EntityModel.Models.Site site = _ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();

            PdfPCell cellTest5 = new PdfPCell(new Phrase("Payment/Direct Deposit to:\n\nOzdocs International Pty Ltd\r\nUnit 4, 7 Packard Avenue Castle Hill NSW 2154 ", myFont1));
            cellTest5.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest5.BorderWidth = 0;
            cellTest5.BackgroundColor = new BaseColor(226, 238, 210);
            _pdfCompAddressTable.AddCell(cellTest5);

            PdfPCell cellTest7 = new PdfPCell(new Phrase("            From:\n\n" + "            " + site.Company + "\n            " + invoice.BillBuildingname + " " + "\n" + "            " + invoice.BillCity + " " + invoice.BillState + " " + invoice.BillPostcode, myFont4));
            cellTest7.BorderWidth = 0;
            cellTest7.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            _pdfCompAddressTable.AddCell(cellTest7);
            _pdfCompAddressTable.WriteSelectedRows(0, -1, 40f, 160.5f, writer.DirectContent);

            PdfPCell cellTest8 = new PdfPCell(new Phrase("Bank Details:\nNational Australia Bank, BSB 082-167, Account No 55 844 0806", myFont1));
            cellTest8.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest8.BorderWidth = 0;
            cellTest8.MinimumHeight = 30f;
            cellTest8.BackgroundColor = new BaseColor(226, 238, 210);
            _pdfBankDetailTable.AddCell(cellTest8);

            PdfPCell cellTest9 = new PdfPCell(new Phrase("\n            Invoice No. " + "\n", myFont4));
            cellTest9.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest9.BorderWidth = 0;
            cellTest9.MinimumHeight = 30f;
            _pdfBankDetailTable.AddCell(cellTest9);

            PdfPCell cellTest10 = new PdfPCell(new Phrase("\n" + invoice.Invoicenumber + "\n", myFont4));
            cellTest10.BorderWidth = 0;
            cellTest10.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest10.MinimumHeight = 30f;
            _pdfBankDetailTable.AddCell(cellTest10);

            PdfPCell cellTest19 = new PdfPCell(new Phrase(" ", myFont1));
            cellTest19.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest19.MinimumHeight = 30f;
            cellTest19.BorderWidth = 0;
            _pdfBankDetailTable.AddCell(cellTest19);

            PdfPCell cellTest11 = new PdfPCell(new Phrase("Remittance to: accounts@ozdocs.com.au ", myFont1));
            cellTest11.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest11.BorderWidth = 0;
            cellTest11.BackgroundColor = new BaseColor(226, 237, 209);
            cellTest11.MinimumHeight = 10f;
            cellTest11.PaddingBottom = 6f;
            _pdfBankDetailTable.AddCell(cellTest11);

            PdfPCell cellTest12 = new PdfPCell(new Phrase("           Amount Paid ", myFont5));
            cellTest12.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
            cellTest12.BorderWidth = 0;
            cellTest12.MinimumHeight = 10f;
            _pdfBankDetailTable.AddCell(cellTest12);

            if (invoice.Paidamount == 0)
            {
                PdfPCell cellTest13 = new PdfPCell(new Phrase(" ", myFont1));
                cellTest13.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest13.PaddingTop = 10;
                cellTest13.MinimumHeight = 10f;
                _pdfBankDetailTable.AddCell(cellTest13);

                PdfPCell cellTest17 = new PdfPCell(new Phrase(" ", myFont1));
                cellTest17.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest17.MinimumHeight = 10f;
                cellTest17.BorderWidth = 0;
                cellTest17.PaddingTop = 10;
                _pdfBankDetailTable.AddCell(cellTest17);
            }
            if (invoice.Paidamount != 0)
            {
                PdfPCell cellTest13 = new PdfPCell(new Phrase("$ " + invoice.Paidamount, myFont1));
                cellTest13.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                // cellTest13.MinimumHeight = 10f;
                // cellTest13.PaddingTop = 10;
                _pdfBankDetailTable.AddCell(cellTest13);

                PdfPCell cellTest17 = new PdfPCell(new Phrase(" ", myFont1));
                cellTest17.HorizontalAlignment = PdfPCell.ALIGN_LEFT;
                cellTest17.MinimumHeight = 10f;
                cellTest17.BorderWidth = 0;
                cellTest17.PaddingTop = 10;
                _pdfBankDetailTable.AddCell(cellTest17);
            }
            _pdfBankDetailTable.WriteSelectedRows(0, -1, 40, 115.5f, writer.DirectContent);
        }
    }
    public partial class Footer : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document doc)
        {
            iTextSharp.text.Font myFont1 = FontFactory.GetFont("Arial", 8.8f, iTextSharp.text.Font.NORMAL, new iTextSharp.text.BaseColor(0, 0, 0));

            Paragraph footer = new Paragraph("\n  OZDOCS INTERNATIONAL PTY LTD    ABN 89 095 021 622    Unit 4, 7 Packard Avenue, Castle Hill NSW 2154    Phone (02) 9899 2000", myFont1);
            footer.Alignment = Element.ALIGN_RIGHT;
            PdfPTable footerTbl = new PdfPTable(1);
            PdfPTable footerTbl1 = new PdfPTable(2);
            footerTbl1.SetWidths(new float[] { 1f, 99f });

            footerTbl.TotalWidth = 550;
            footerTbl1.TotalWidth = 550;
            footerTbl.HorizontalAlignment = Element.ALIGN_LEFT;

            PdfPCell cell = new PdfPCell(footer);
            cell.Border = 0;
            cell.PaddingBottom = 10;
            footerTbl.AddCell(cell);

            PdfPCell cell1 = new PdfPCell(new Phrase(""));
            cell1.Border = 1;
            cell1.BorderWidthTop = 1.5f;
            cell1.BorderColor = new BaseColor(255, 255, 255);
            footerTbl1.AddCell(cell1);

            PdfPCell cell2 = new PdfPCell(new Phrase(" "));
            cell2.Border = 1;
            cell2.BorderWidthTop = 1.5f;
            footerTbl1.AddCell(cell2);

            footerTbl.WriteSelectedRows(0, -1, 21, 50, writer.DirectContent);
            footerTbl1.WriteSelectedRows(0, -1, 21, 20, writer.DirectContent);
        }
    }
}