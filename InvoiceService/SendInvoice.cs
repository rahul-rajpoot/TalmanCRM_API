using BusinessTeir.BusinessObjects;
using BusinessTeir.Framework.Validation;
using DAOTier.Exceptions;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.Map.WebForms.BingMaps;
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
                        DateTime onlineDate;


                        DateTime CurrentDate = new  DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

                        if (site.BillingMaintenanceExpiry != null)
                        {
                            var date1 = DateTime.Parse(site.BillingMaintenanceExpiry.ToString()).AddYears(1);
                            var date2 = DateTime.Parse(site.BillingMaintenanceExpiry.ToString());
                            date2 = date2.AddDays(1);

                            string MediflexDate = (site.BillingMaintenanceExpiry).ToString();
                            DateTime MediflexParseDate = DateTime.Parse( MediflexDate);
                            TimeSpan Days = MediflexParseDate - CurrentDate;
                            MediDays = (int)Days.TotalDays;

                            if (site.MediflexCoreFlag != true && MediDays == 42)
                            {
                                var MediflexCore = itemsList.Where(x => x.Code.Equals("64")).FirstOrDefault();
                                Invoiceitem MediflexCoreinvoiceitem = new Invoiceitem();

                                MediflexCoreinvoiceitem.Itemcode = MediflexCore.Code;
                                MediflexCoreinvoiceitem.Quantity = site.BillingLicenseCount;
                                MediflexCoreinvoiceitem.Unitpriceextax = site.BillingMaintenanceFeePerlicenseExtax;
                                MediflexCoreinvoiceitem.Linetotalextax = site.BillingMaintenanceFeeExtax;
                                MediAmount = site.BillingMaintenanceFeeExtax;
                                MediflexCoreinvoiceitem.Itemdescription = "MediFlex Annual Software Maintenance Agreement" + " - " + site.BillingLicenseCount + " Licences Renewal:\nfor the period " + date2.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat) + " - " + date1.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat);
                                MediflexCoreinvoiceitem.Linetype = 1;
                                site.MediflexCoreFlag = true;
                                invoices.Add(MediflexCoreinvoiceitem);
                            }
                        }
                        if (site.ClinicalSubscriptionExpiry != null)
                        {
                            var date1 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString()).AddYears(1);
                            var date2 = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString());
                            date2 = date2.AddDays(1);

                            string ClinicalDate = (site.ClinicalSubscriptionExpiry).ToString();
                            DateTime ClinicalParseDate = DateTime.Parse(ClinicalDate);
                            TimeSpan Days = ClinicalParseDate - CurrentDate;
                            ClinicalDays = (int)Days.TotalDays;

                            if (site.ClinicalFlag != true && ClinicalDays == 42)
                            {
                                var ClinicalItem = itemsList.Where(x => x.Code.Equals("70")).FirstOrDefault();
                                Invoiceitem Clinicalinvoiceitem = new Invoiceitem();

                                Clinicalinvoiceitem.Itemcode = ClinicalItem.Code;
                                Clinicalinvoiceitem.Quantity = site.ClinicalLicenseCount == null ? site.ClinicalLicenseCount = 0 : site.ClinicalLicenseCount;
                                Clinicalinvoiceitem.Unitpriceextax = site.ClinicalSubscriptionFeePerlicenseExtax == null ? site.ClinicalSubscriptionFeePerlicenseExtax : site.ClinicalSubscriptionFeePerlicenseExtax;
                                Clinicalinvoiceitem.Linetotalextax = site.ClinicalSubscriptionFeeExtax == null ? site.ClinicalSubscriptionFeeExtax = 0 : site.ClinicalSubscriptionFeeExtax;
                                ClinicalAmount = site.ClinicalSubscriptionFeeExtax == null ? site.ClinicalSubscriptionFeeExtax = 0 : site.ClinicalSubscriptionFeeExtax; ;
                                Clinicalinvoiceitem.Itemdescription = "MediFlex Clinical Subscription Licence Renewal" + ",\nfor the period: " + date2.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat) + " - " + date1.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat);
                                Clinicalinvoiceitem.Linetype = 1;
                                site.ClinicalFlag = true;
                                invoices.Add(Clinicalinvoiceitem);
                            }
                        }

                        var smsSummaryList1 = _ctx.SmsSummaries.Where(x => x.InvoiceNumber == null && x.SiteId == site.SiteId).ToList();
                        if (smsSummaryList1.Count > 0)
                        {
                            string test=null;
                            foreach (var sms in smsSummaryList1)
                            {
                                smsCount = smsCount + sms.Units;
                                smsAmount = smsAmount + sms.Amount;
                                test = sms.BillingMonth;
                            }
                            var date1 = DateTime.Parse(test.ToString());

                            var Smssummery = itemsList.Where(x => x.Code.Equals("80")).FirstOrDefault();
                            Invoiceitem SmsSummaryinvoiceitem = new Invoiceitem();

                            SmsSummaryinvoiceitem.Itemcode = Smssummery.Code;
                            SmsSummaryinvoiceitem.Quantity = smsCount;
                            SmsSummaryinvoiceitem.Unitpriceextax = Smssummery.Unitpriceextax;
                            SmsSummaryinvoiceitem.Linetotalextax = smsAmount;
                            SmsSummaryinvoiceitem.Itemdescription = "SMS Messaging Charges "+"(" + SmsSummaryinvoiceitem.Quantity + " Messages @16c per message " + date1.ToString("MMM yyyy") + ")";
                            SmsSummaryinvoiceitem.Linetype = 1;

                            invoices.Add(SmsSummaryinvoiceitem);
                        }

                        var onlineBookingList = _ctx.OnlineBookings.Where(x => x.Invoice == null && x.SiteId == site.SiteId && x.Status == 0).ToList();
                        if (onlineBookingList.Count > 0)
                        {
                            string OnlineDate = null;
                            foreach (var onlineBooking in onlineBookingList)
                            {
                                onlineCount = onlineCount + onlineBooking.Count;
                                onlineAmount = onlineAmount + onlineBooking.Amount;
                                OnlineDate = onlineBooking.BillingMonth;
                            }
                            var date1 = DateTime.Parse(OnlineDate.ToString());
                            var onlinebooking = itemsList.Where(x => x.Code.Equals("81")).FirstOrDefault();
                            Invoiceitem OnlineBookinginvoiceitem = new Invoiceitem();

                            OnlineBookinginvoiceitem.Itemcode = onlinebooking.Code;
                            OnlineBookinginvoiceitem.Quantity = onlineCount;
                            OnlineBookinginvoiceitem.Unitpriceextax = onlinebooking.Unitpriceextax;
                            OnlineBookinginvoiceitem.Linetotalextax = onlineAmount;
                            OnlineBookinginvoiceitem.Itemdescription = "Online Bookings (" + OnlineBookinginvoiceitem.Quantity + " Doctors for " + date1.ToString("MMMM yyyy") + ")";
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
