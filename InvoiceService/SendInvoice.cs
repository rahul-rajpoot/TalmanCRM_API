using BusinessTeir.BusinessObjects;
using BusinessTeir.Framework.Validation;
using DAOTier.Exceptions;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace InvoiceService
{
    public class SendInvoice : RootManager
    {
        public void ReadInvoice()
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    Console.WriteLine("-------We have enter for creating invoice-------- ");
                    List<SmsSummary> smsSummary1 = new List<SmsSummary>();
                    List<SmsSummary> final_smsSummary = new List<SmsSummary>();
                    List<OnlineBooking> newOnlineBooking = new List<OnlineBooking>();
                    List<OnlineBooking> finalOnlineBooking = new List<OnlineBooking>();
                    List<Item> itemsList = _ctx.Items.Where(x => x.Code == "80" || x.Code == "81" || x.Code == "70" || x.Code == "64").ToList();
                    var siteList = _ctx.Sites.Where(x => x.Status == 1).ToList();
                    foreach (var site in siteList)
                    {
                        Console.WriteLine("-------We have enter in site-------- "+ site.SiteId);
                        Invoice invoice = new Invoice();
                        List<Invoiceitem> invoices = new List<Invoiceitem>();

                        int MediDays = 0;
                        int ClinicalDays = 0;
                        decimal? MediAmount = 0;
                        decimal? ClinicalAmount = 0;
                        int? smsCount = 0;
                        decimal? smsAmount = 0;
                        int? onlineCount = 0;
                        decimal? onlineAmount = 0;


                        DateTime CurrentDate = DateTime.Now;

                        if (site.BillingMaintenanceExpiry != null)
                        {
                            string MediflexDate = (site.BillingMaintenanceExpiry).ToString();
                            DateTime MediflexParseDate = DateTime.Parse(MediflexDate);
                            TimeSpan Days = MediflexParseDate - CurrentDate;
                            MediDays = (int)Days.TotalDays;

                            if (site.MediflexCoreFlag != true && MediDays <= 42 && MediDays != 0 && MediDays > 0)
                            {
                                var Smssummery = itemsList.Where(x => x.Code.Equals("64")).FirstOrDefault();
                                Invoiceitem SmsSummaryinvoiceitem = new Invoiceitem();

                                SmsSummaryinvoiceitem.Itemcode = Smssummery.Code;
                                SmsSummaryinvoiceitem.Quantity = site.BillingLicenseCount;
                                SmsSummaryinvoiceitem.Unitpriceextax = site.BillingMaintenanceFeePerlicenseExtax;
                                SmsSummaryinvoiceitem.Linetotalextax = site.BillingMaintenanceFeeExtax;
                                MediAmount = site.BillingMaintenanceFeeExtax;
                                SmsSummaryinvoiceitem.Itemdescription = Smssummery.Description;
                                SmsSummaryinvoiceitem.Linetype = 1;
                                site.MediflexCoreFlag = true;
                                invoices.Add(SmsSummaryinvoiceitem);
                            }
                        }
                        if (site.ClinicalSubscriptionExpiry != null)
                        {
                            string ClinicalDate = (site.ClinicalSubscriptionExpiry).ToString();
                            DateTime ClinicalParseDate = DateTime.Parse(ClinicalDate);
                            TimeSpan Days = ClinicalParseDate - CurrentDate;
                            ClinicalDays = (int)Days.TotalDays;

                            if (site.ClinicalFlag != true && ClinicalDays <= 42 && ClinicalDays != 0 && ClinicalDays > 0)
                            {
                                var Smssummery = itemsList.Where(x => x.Code.Equals("70")).FirstOrDefault();
                                Invoiceitem SmsSummaryinvoiceitem = new Invoiceitem();

                                SmsSummaryinvoiceitem.Itemcode = Smssummery.Code;
                                SmsSummaryinvoiceitem.Quantity = site.ClinicalLicenseCount == null ? site.ClinicalLicenseCount = 0 : site.ClinicalLicenseCount;
                                SmsSummaryinvoiceitem.Unitpriceextax = site.ClinicalSubscriptionFeePerlicenseExtax == null ? site.ClinicalSubscriptionFeePerlicenseExtax : site.ClinicalSubscriptionFeePerlicenseExtax;
                                SmsSummaryinvoiceitem.Linetotalextax = site.ClinicalSubscriptionFeeExtax == null ? site.ClinicalSubscriptionFeeExtax = 0 : site.ClinicalSubscriptionFeeExtax;
                                ClinicalAmount = site.ClinicalSubscriptionFeeExtax == null ? site.ClinicalSubscriptionFeeExtax = 0 : site.ClinicalSubscriptionFeeExtax; ;
                                SmsSummaryinvoiceitem.Itemdescription = Smssummery.Description;
                                SmsSummaryinvoiceitem.Linetype = 1;
                                site.ClinicalFlag = true;
                                invoices.Add(SmsSummaryinvoiceitem);
                            }
                        }

                        var smsSummaryList1 = _ctx.SmsSummaries.Where(x => x.InvoiceNumber == null && x.SiteId == site.SiteId).ToList();
                        Console.WriteLine("-------We have enter in SmsSummary-------- "+ smsSummaryList1.Count);
                        if (smsSummaryList1.Count > 0)
                        {
                            foreach (var sms in smsSummaryList1)
                            {
                                smsCount = smsCount + sms.Units;
                                smsAmount = smsAmount + sms.Amount;
                            }
                            var Smssummery = itemsList.Where(x => x.Code.Equals("80")).FirstOrDefault();
                            Invoiceitem SmsSummaryinvoiceitem = new Invoiceitem();

                            SmsSummaryinvoiceitem.Itemcode = Smssummery.Code;
                            SmsSummaryinvoiceitem.Quantity = smsCount;
                            SmsSummaryinvoiceitem.Unitpriceextax = Smssummery.Unitpriceextax;
                            SmsSummaryinvoiceitem.Linetotalextax = smsAmount;
                            SmsSummaryinvoiceitem.Itemdescription = Smssummery.Description;
                            SmsSummaryinvoiceitem.Linetype = 1;

                            invoices.Add(SmsSummaryinvoiceitem);
                        }

                        var onlineBookingList = _ctx.OnlineBookings.Where(x => x.Invoice == null && x.SiteId == site.SiteId && x.Status == 0).ToList();
                        Console.WriteLine("-------We have enter in OnlineBooking-------- "+ onlineBookingList.Count);
                        if (onlineBookingList.Count > 0)
                        {
                            foreach (var onlineBooking in onlineBookingList)
                            {
                                onlineCount = onlineCount + onlineBooking.Count;
                                onlineAmount = onlineAmount + onlineBooking.Amount;
                            }
                            var onlinebooking = itemsList.Where(x => x.Code.Equals("81")).FirstOrDefault();
                            Invoiceitem OnlineBookinginvoiceitem = new Invoiceitem();
                            OnlineBookinginvoiceitem.Itemcode = onlinebooking.Code;
                            OnlineBookinginvoiceitem.Quantity = onlineCount;
                            OnlineBookinginvoiceitem.Unitpriceextax = onlinebooking.Unitpriceextax;
                            OnlineBookinginvoiceitem.Linetotalextax = onlineAmount;
                            OnlineBookinginvoiceitem.Itemdescription = onlinebooking.Description;
                            OnlineBookinginvoiceitem.Linetype = 1;
                            invoices.Add(OnlineBookinginvoiceitem);
                        }

                        if (onlineAmount + smsAmount + MediAmount + ClinicalAmount >= 20)
                        {
                            invoice.SiteId = site.SiteId;
                            if (site.PaymentTermsIndays != null && site.PaymentTermsIndays != 0)
                            {
                                DateTime currentDate = DateTime.Now;
                                DateTime addDate = currentDate.AddDays((int)site.PaymentTermsIndays);
                                invoice.Duedate = LocalDateTime.FromDateTime(addDate);
                            }
                            else
                            {
                                DateTime currentDate = DateTime.Now;
                                DateTime addDate = currentDate.AddDays(7);
                                invoice.Duedate = LocalDateTime.FromDateTime(addDate);
                            }
                            invoice.invoiceItemList = invoices;
                            invoice.Invoicetotalexgst = ((decimal)onlineAmount + (decimal)smsAmount + (decimal)MediAmount + (decimal)ClinicalAmount);
                            invoice.Invoicegst = (invoice.Invoicetotalexgst * 10) / 100;
                            invoice.Invoicetotalinclgst = invoice.Invoicegst + invoice.Invoicetotalexgst;
                            invoice.Paidamount = 0;
                            invoice.Totalcreditamount = 0;
                            invoice.BillBuildingname = site.AddressLine1;
                            invoice.BillStreetname = site.AddressLine2;
                            invoice.BillCity = site.City;
                            invoice.BillState = site.State;
                            invoice.BillCountry = site.Country;
                            invoice.BillPostcode = site.Postcode;
                            invoice.BillEmail = site.BillEmail;
                            var dbInvoice = this.CreateInvoice(invoice);
                            this.SiteUpdate(site);
                            this.SmsSummaryUpdateInvoice(smsSummaryList1, dbInvoice.Invoicenumber);
                            this.OnlineBookingUpdateInvoice(onlineBookingList, dbInvoice.Invoicenumber);

                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    PrintingLog printingLog = new PrintingLog();
                    printingLog.Message = ex.Message;
                    printingLog.StackTrace = ex.StackTrace;
                    printingLog.Time = LocalDateTime.FromDateTime(DateTime.Now);
                    throw new ErrorMessageException(String.Format("Problem while Creating Invoice. Error: {0}", ex.Message));
                }
            }
        }

        private void SiteUpdate(Site site)
        {
            site.Lastupdatedate = LocalDateTime.FromDateTime(DateTime.Now);
            GetSiteRepository().Update(site);
        }

        private void OnlineBookingUpdateInvoice(List<OnlineBooking> onlineBookingList, string invoicenumber)
        {
            if (onlineBookingList.Count > 0)
            {
                foreach (var onlineBooking in onlineBookingList)
                {
                    onlineBooking.Invoice = invoicenumber;
                    onlineBooking.InvoiceDate = LocalDateTime.FromDateTime(DateTime.Now);
                    GetOnlineBookingRepository().Update(onlineBooking);
                }
            }
        }

        private void SmsSummaryUpdateInvoice(List<SmsSummary> smsSummaryList1, string invoicenumber)
        {
            if (smsSummaryList1.Count > 0)
            {
                foreach (var smssummary in smsSummaryList1)
                {
                    smssummary.InvoiceNumber = invoicenumber;
                    smssummary.InvoiceDate = LocalDateTime.FromDateTime(DateTime.Now);
                    GetSmsSummaryRepository().Update(smssummary);
                }
            }
        }

        public Invoice CreateInvoice(Invoice invoice)
        {
            string query = String.Format("SELECT * FROM Setting where next_invoicenumber =(Select Max(next_invoicenumber) from Setting)");
            Setting setting = this._ctx.Settings.FromSqlRaw(query).FirstOrDefault();
            string addNextInvoice = setting.InvoicenumberPrefix + setting.NextInvoicenumber;
            if (invoice.Invoicenumber == null)
            {
                invoice.Invoicenumber = addNextInvoice;
            }
            Setting setting1 = new Setting();
            string input = setting.NextInvoicenumber;
            string pattern = @"\d+";
            Match match = Regex.Match(input, pattern);
            if (match.Success)
            {
                int num = int.Parse(match.Value);
                num++;
                string newNum = num.ToString("D8");
                string output = Regex.Replace(input, pattern, newNum);
                Console.WriteLine(output);
                setting1.NextInvoicenumber = output;
            }
            setting1.NextSiteId = "";
            setting1.InvoicenumberPrefix = setting.InvoicenumberPrefix;
            GetSettingRepository().Create(setting1);

            invoice.Invoicedate = LocalDateTime.FromDateTime(DateTime.Now);
            invoice.Issuedate = LocalDateTime.FromDateTime(DateTime.Now);
            invoice.Outstandingamount = invoice.Invoicetotalinclgst - invoice.Paidamount;
            invoice.Status = 0;
            invoice.Currency = "$";
            GetInvoiceRepository().Create(invoice);
            if (invoice.invoiceItemList != null)
            {
                /*this._ctx.Database.ExecuteSqlRaw(string.Format("delete from invoiceitem where  invoicenumber ='{0}'", invoice.Invoicenumber));
                this._ctx.SaveChanges();*/
                foreach (Invoiceitem invoiceitem in invoice.invoiceItemList)
                {
                    Invoiceitem invoiceitem1 = new Invoiceitem();
                    if (invoiceitem.Itemcode != null)
                    {
                        invoiceitem1.Invoicenumber = invoice.Invoicenumber;
                        invoiceitem1.Linetype = invoiceitem.Linetype;
                        invoiceitem1.Itemcode = invoiceitem.Itemcode;
                        invoiceitem1.Itemdescription = invoiceitem.Itemdescription;
                        invoiceitem1.Unitpriceextax = invoiceitem.Unitpriceextax;
                        invoiceitem1.Quantity = invoiceitem.Quantity;
                        invoiceitem1.Linetotalextax = invoiceitem.Linetotalextax;
                        GetInvoiceItemRepository().Create(invoiceitem1);
                    }
                }
            }
            return invoice;
        }
    }
}
