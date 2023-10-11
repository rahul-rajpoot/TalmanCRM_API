using BusinessTeir.BusinessObjects;
using DAOTier.Exceptions;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Org.BouncyCastle.Math.EC.Rfc7748;
using System.Linq;
using System.Text.RegularExpressions;

namespace InvoiceService
{
    public class CreateInvoiceService : RootManager
    {

        public void onCreateInvoiceService()
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this.CreateInvoiceLicenseFee();
                    this.CreateInvoiceSmsSummaryandOnlineBoking();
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

        private void CreateInvoiceLicenseFee()
        {
            List<Item> itemsList = _ctx.Items.Where(x => x.Code == "70" || x.Code == "64").ToList();
            var siteList = _ctx.Sites.Where(x => x.Status == 1).ToList();
            foreach (var site in siteList)
            {
                Invoice invoice = new Invoice();
                List<Invoiceitem> invoiceitem = new List<Invoiceitem>();

                int MediflexRemainExpiryDays = 0;
                int ClinicalRemainExpiryDays = 0;
                decimal? MediflexTotalAmount = 0;
                decimal? ClinicalTotalAmount = 0;

                DateTime CurrentDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

                if (site.BillingMaintenanceExpiry != null)
                {
                    var ToDate = DateTime.Parse(site.BillingMaintenanceExpiry.ToString()).AddYears(1);
                    var FromDate = DateTime.Parse(site.BillingMaintenanceExpiry.ToString());
                    FromDate = FromDate.AddDays(1);

                    string MediflexDate = (site.BillingMaintenanceExpiry).ToString();
                    DateTime MediflexParseDate = DateTime.Parse(MediflexDate);
                    TimeSpan Days = MediflexParseDate - CurrentDate;
                    MediflexRemainExpiryDays = (int)Days.TotalDays;

                    if (site.MediflexCoreFlag != true && MediflexRemainExpiryDays <= 42 && MediflexRemainExpiryDays != 0)
                    {
                        var MediflexCore = itemsList.Where(x => x.Code.Equals("64")).FirstOrDefault();
                        Invoiceitem MediflexCoreinvoiceitem = new Invoiceitem();

                        MediflexCoreinvoiceitem.Itemcode = MediflexCore.Code;
                        MediflexCoreinvoiceitem.Quantity = site.BillingLicenseCount;
                        MediflexCoreinvoiceitem.Unitpriceextax = site.BillingMaintenanceFeePerlicenseExtax;
                        MediflexCoreinvoiceitem.Linetotalextax = site.BillingMaintenanceFeeExtax;
                        MediflexTotalAmount = site.BillingMaintenanceFeeExtax;
                        MediflexCoreinvoiceitem.Itemdescription = "MediFlex Annual Software Maintenance Agreement" + " - " + site.BillingLicenseCount + " Licences Renewal:\nfor the period "
                        + FromDate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat) + " - " + ToDate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat);
                        MediflexCoreinvoiceitem.Linetype = 1;
                        site.MediflexCoreFlag = true;
                        invoiceitem.Add(MediflexCoreinvoiceitem);
                    }
                }
                if (site.ClinicalSubscriptionExpiry != null)
                {
                    var ToDate = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString()).AddYears(1);
                    var FromDate = DateTime.Parse(site.ClinicalSubscriptionExpiry.ToString());
                    FromDate = FromDate.AddDays(1);

                    string ClinicalDate = (site.ClinicalSubscriptionExpiry).ToString();
                    DateTime ClinicalParseDate = DateTime.Parse(ClinicalDate);
                    TimeSpan Days = ClinicalParseDate - CurrentDate;
                    ClinicalRemainExpiryDays = (int)Days.TotalDays;

                    if (site.ClinicalFlag != true && ClinicalRemainExpiryDays <= 42 && ClinicalRemainExpiryDays != 0 && site.ClinicalLicenseCount != 0)
                    {
                        var ClinicalItem = itemsList.Where(x => x.Code.Equals("70")).FirstOrDefault();
                        Invoiceitem Clinicalinvoiceitem = new Invoiceitem();

                        Clinicalinvoiceitem.Itemcode = ClinicalItem.Code;
                        Clinicalinvoiceitem.Quantity = site.ClinicalLicenseCount == null ? site.ClinicalLicenseCount = 0 : site.ClinicalLicenseCount;
                        Clinicalinvoiceitem.Unitpriceextax = site.ClinicalSubscriptionFeePerlicenseExtax == null ? site.ClinicalSubscriptionFeePerlicenseExtax : site.ClinicalSubscriptionFeePerlicenseExtax;
                        Clinicalinvoiceitem.Linetotalextax = site.ClinicalSubscriptionFeeExtax == null ? site.ClinicalSubscriptionFeeExtax = 0 : site.ClinicalSubscriptionFeeExtax;
                        ClinicalTotalAmount = site.ClinicalSubscriptionFeeExtax == null ? site.ClinicalSubscriptionFeeExtax = 0 : site.ClinicalSubscriptionFeeExtax; ;
                        Clinicalinvoiceitem.Itemdescription = "MediFlex Clinical Subscription Licence Renewal" + ",\nfor the period: " + FromDate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat)
                            + " - " + ToDate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat);
                        Clinicalinvoiceitem.Linetype = 1;
                        site.ClinicalFlag = true;
                        invoiceitem.Add(Clinicalinvoiceitem);
                    }
                }
                if (invoiceitem.Count > 0) {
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
                    invoice.invoiceItemList = invoiceitem;
                    invoice.Invoicetotalexgst = (decimal)MediflexTotalAmount + (decimal)ClinicalTotalAmount;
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
                }
            }
        }

        private void Pre_CreateInvoiceSMSandOnline()
        {
            List<Item> itemsList = _ctx.Items.Where(x => x.Code == "80" || x.Code == "81").ToList();

            var SmsSummaryList = _ctx.SmsSummaries.Where(x => x.InvoiceNumber == null).ToList().GroupBy(x => x.SiteId).Select(x => new { SiteId = x.Key, BillingMonth = x.First().BillingMonth, Units = x.Sum(y => y.Units), Amounts = x.Sum(y => y.Amount) }).ToList();

            if (SmsSummaryList.Count > 0)
            {
                foreach (var SMSSummary in SmsSummaryList)
                {
                    var OnlineBookingList = _ctx.OnlineBookings.Where(x => x.Invoice == null && x.SiteId == SMSSummary.SiteId).ToList().GroupBy(x => x.SiteId).Select(x => new { SiteId = x.Key, BillingMonth = x.First().BillingMonth, Units = x.Sum(y => y.Count), Amounts = x.Sum(y => y.Amount) }).ToList();
                    if (OnlineBookingList.Count > 0)
                    {
                        List<Invoiceitem> BothInvoiceItem = new List<Invoiceitem>();
                        foreach (var onlineBooking in OnlineBookingList)
                        {
                            Invoice invoice = new Invoice();
                            var GetSmsSummaryItemList = itemsList.Where(x => x.Code.Equals("80")).FirstOrDefault();
                            Invoiceitem SmsSummaryinvoiceitem = new Invoiceitem();
                            string SmsSummaryParseDate = null;
                            SmsSummaryParseDate = SMSSummary.BillingMonth;
                            var SmsSummaryMonth = DateTime.Parse(SmsSummaryParseDate.ToString());

                            SmsSummaryinvoiceitem.Itemcode = GetSmsSummaryItemList.Code;
                            SmsSummaryinvoiceitem.Quantity = SMSSummary.Units;
                            SmsSummaryinvoiceitem.Unitpriceextax = GetSmsSummaryItemList.Unitpriceextax;
                            SmsSummaryinvoiceitem.Linetotalextax = SMSSummary.Amounts;
                            SmsSummaryinvoiceitem.Itemdescription = "SMS Messaging Charges " + "(" + SmsSummaryinvoiceitem.Quantity + " Messages @16c per message " + SmsSummaryMonth.ToString("MMM yyyy") + ")";
                            SmsSummaryinvoiceitem.Linetype = 1;
                            BothInvoiceItem.Add(SmsSummaryinvoiceitem);

                            var GetOnlineBookingItemList = itemsList.Where(x => x.Code.Equals("81")).FirstOrDefault();
                            Invoiceitem OnlineBookinginvoiceitem = new Invoiceitem();
                            string ParseDate = null;
                            ParseDate = onlineBooking.BillingMonth;
                            var OnlineBillingMonth = DateTime.Parse(ParseDate.ToString());

                            OnlineBookinginvoiceitem.Itemcode = GetOnlineBookingItemList.Code;
                            OnlineBookinginvoiceitem.Quantity = onlineBooking.Units;
                            OnlineBookinginvoiceitem.Unitpriceextax = GetOnlineBookingItemList.Unitpriceextax;
                            OnlineBookinginvoiceitem.Linetotalextax = onlineBooking.Amounts;
                            OnlineBookinginvoiceitem.Itemdescription = "Online Bookings (" + OnlineBookinginvoiceitem.Quantity + " Doctors for " + OnlineBillingMonth.ToString("MMMM yyyy") + ")";
                            OnlineBookinginvoiceitem.Linetype = 1;
                            BothInvoiceItem.Add(OnlineBookinginvoiceitem);

                            invoice.SiteId = SMSSummary.SiteId;
                            Site site = GetSiteRepository().Get(SMSSummary.SiteId);
                            if (site != null)
                            {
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
                                if (SMSSummary.Amounts + onlineBooking.Amounts >= 20)
                                {
                                    invoice.invoiceItemList = BothInvoiceItem;
                                    invoice.Invoicetotalexgst = ((decimal)SMSSummary.Amounts + (decimal)onlineBooking.Amounts);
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
                                    this.SmsSummaryUpdateInvoice(SMSSummary.SiteId, dbInvoice.Invoicenumber);
                                    this.OnlineBookingUpdateInvoice(onlineBooking.SiteId, dbInvoice.Invoicenumber);
                                }
                            }
                        }
                    }
                    else
                    {
                        List<Invoiceitem> InvoiceItemforSmsSummary = new List<Invoiceitem>();
                        Invoice createInvoiceSmsSummary = new Invoice();
                        var GetSmsSummaryItemList = itemsList.Where(x => x.Code.Equals("80")).FirstOrDefault();
                        Invoiceitem SmsSummaryinvoiceitem = new Invoiceitem();
                        string SmsSummaryParseDate = null;
                        SmsSummaryParseDate = SMSSummary.BillingMonth;
                        var SmsSummaryMonth = DateTime.Parse(SmsSummaryParseDate.ToString());

                        SmsSummaryinvoiceitem.Itemcode = GetSmsSummaryItemList.Code;
                        SmsSummaryinvoiceitem.Quantity = SMSSummary.Units;
                        SmsSummaryinvoiceitem.Unitpriceextax = GetSmsSummaryItemList.Unitpriceextax;
                        SmsSummaryinvoiceitem.Linetotalextax = SMSSummary.Amounts;
                        SmsSummaryinvoiceitem.Itemdescription = "SMS Messaging Charges " + "(" + SmsSummaryinvoiceitem.Quantity + " Messages @16c per message " + SmsSummaryMonth.ToString("MMM yyyy") + ")";
                        SmsSummaryinvoiceitem.Linetype = 1;
                        InvoiceItemforSmsSummary.Add(SmsSummaryinvoiceitem);

                        createInvoiceSmsSummary.SiteId = SMSSummary.SiteId;
                        Site site = GetSiteRepository().Get(SMSSummary.SiteId);
                        if (site != null)
                        {
                            if (site.PaymentTermsIndays != null && site.PaymentTermsIndays != 0)
                            {
                                DateTime currentDate = DateTime.Now;
                                DateTime addDate = currentDate.AddDays((int)site.PaymentTermsIndays);
                                createInvoiceSmsSummary.Duedate = LocalDateTime.FromDateTime(addDate);
                            }
                            else
                            {
                                DateTime currentDate = DateTime.Now;
                                DateTime addDate = currentDate.AddDays(7);
                                createInvoiceSmsSummary.Duedate = LocalDateTime.FromDateTime(addDate);
                            }
                            if (SMSSummary.Amounts >= 20)
                            {
                                createInvoiceSmsSummary.invoiceItemList = InvoiceItemforSmsSummary;
                                createInvoiceSmsSummary.Invoicetotalexgst = ((decimal)SMSSummary.Amounts);
                                createInvoiceSmsSummary.Invoicegst = (createInvoiceSmsSummary.Invoicetotalexgst * 10) / 100;
                                createInvoiceSmsSummary.Invoicetotalinclgst = createInvoiceSmsSummary.Invoicegst + createInvoiceSmsSummary.Invoicetotalexgst;
                                createInvoiceSmsSummary.Paidamount = 0;
                                createInvoiceSmsSummary.Totalcreditamount = 0;
                                createInvoiceSmsSummary.BillBuildingname = site.AddressLine1;
                                createInvoiceSmsSummary.BillStreetname = site.AddressLine2;
                                createInvoiceSmsSummary.BillCity = site.City;
                                createInvoiceSmsSummary.BillState = site.State;
                                createInvoiceSmsSummary.BillCountry = site.Country;
                                createInvoiceSmsSummary.BillPostcode = site.Postcode;
                                createInvoiceSmsSummary.BillEmail = site.BillEmail;
                                var dbInvoice = this.CreateInvoice(createInvoiceSmsSummary);
                                this.SmsSummaryUpdateInvoice(SMSSummary.SiteId, dbInvoice.Invoicenumber);
                            }
                        }
                    }
                }
            }
            var OnlyOnlineBookingList = _ctx.OnlineBookings.Where(x => x.Invoice == null).ToList().GroupBy(x => x.SiteId).Select(x => new { SiteId = x.Key, BillingMonth = x.First().BillingMonth, Units = x.Sum(y => y.Count), Amounts = x.Sum(y => y.Amount) }).ToList();
            if (OnlyOnlineBookingList.Count > 0)
            {

                foreach (var onlineBooking in OnlyOnlineBookingList)
                {
                    List<Invoiceitem> InvoiceItemforOnline = new List<Invoiceitem>();
                    Invoice createInvoiceOnlineBooking = new Invoice();
                    var GetOnlineBookingItemList = itemsList.Where(x => x.Code.Equals("81")).FirstOrDefault();
                    Invoiceitem OnlineBookinginvoiceitem = new Invoiceitem();
                    string ParseDate = null;
                    ParseDate = onlineBooking.BillingMonth;
                    var OnlineBillingMonth = DateTime.Parse(ParseDate.ToString());

                    OnlineBookinginvoiceitem.Itemcode = GetOnlineBookingItemList.Code;
                    OnlineBookinginvoiceitem.Quantity = onlineBooking.Units;
                    OnlineBookinginvoiceitem.Unitpriceextax = GetOnlineBookingItemList.Unitpriceextax;
                    OnlineBookinginvoiceitem.Linetotalextax = onlineBooking.Amounts;
                    OnlineBookinginvoiceitem.Itemdescription = "Online Bookings (" + OnlineBookinginvoiceitem.Quantity + " Doctors for " + OnlineBillingMonth.ToString("MMMM yyyy") + ")";
                    OnlineBookinginvoiceitem.Linetype = 1;
                    InvoiceItemforOnline.Add(OnlineBookinginvoiceitem);

                    createInvoiceOnlineBooking.SiteId = onlineBooking.SiteId;
                    Site site = GetSiteRepository().Get(onlineBooking.SiteId);
                    if (site != null)
                    {
                        if (site.PaymentTermsIndays != null && site.PaymentTermsIndays != 0)
                        {
                            DateTime currentDate = DateTime.Now;
                            DateTime addDate = currentDate.AddDays((int)site.PaymentTermsIndays);
                            createInvoiceOnlineBooking.Duedate = LocalDateTime.FromDateTime(addDate);
                        }
                        else
                        {
                            DateTime currentDate = DateTime.Now;
                            DateTime addDate = currentDate.AddDays(7);
                            createInvoiceOnlineBooking.Duedate = LocalDateTime.FromDateTime(addDate);
                        }
                        if (onlineBooking.Amounts >= 20)
                        {
                            createInvoiceOnlineBooking.invoiceItemList = InvoiceItemforOnline;
                            createInvoiceOnlineBooking.Invoicetotalexgst = ((decimal)onlineBooking.Amounts);
                            createInvoiceOnlineBooking.Invoicegst = (createInvoiceOnlineBooking.Invoicetotalexgst * 10) / 100;
                            createInvoiceOnlineBooking.Invoicetotalinclgst = createInvoiceOnlineBooking.Invoicegst + createInvoiceOnlineBooking.Invoicetotalexgst;
                            createInvoiceOnlineBooking.Paidamount = 0;
                            createInvoiceOnlineBooking.Totalcreditamount = 0;
                            createInvoiceOnlineBooking.BillBuildingname = site.AddressLine1;
                            createInvoiceOnlineBooking.BillStreetname = site.AddressLine2;
                            createInvoiceOnlineBooking.BillCity = site.City;
                            createInvoiceOnlineBooking.BillState = site.State;
                            createInvoiceOnlineBooking.BillCountry = site.Country;
                            createInvoiceOnlineBooking.BillPostcode = site.Postcode;
                            createInvoiceOnlineBooking.BillEmail = site.BillEmail;
                            var dbInvoice = this.CreateInvoice(createInvoiceOnlineBooking);
                            this.OnlineBookingUpdateInvoice(onlineBooking.SiteId, dbInvoice.Invoicenumber);
                        }
                    }
                }
            }
        }
        private void CreateInvoiceSmsSummaryandOnlineBoking()
        {
            List<string> SiteIdList = _ctx.SmsSummaries.Where(x => x.InvoiceNumber == null).Select(x => x.SiteId).Distinct().ToList();

            List<string> onlineBookingSiteId = _ctx.OnlineBookings.Where(x => x.Invoice == null).Select(x => x.SiteId).Distinct().ToList();
            if (onlineBookingSiteId.Count > 0)
            {
                if (SiteIdList.Count > 0)
                {
                    foreach (string s in onlineBookingSiteId)
                    {
                        if (SiteIdList.Contains(s))
                        {

                        }
                        else
                        {
                            SiteIdList.Add(s);
                        }
                    }
                }
                else
                {
                    SiteIdList = onlineBookingSiteId;
                }
            }
            if (SiteIdList.Count > 0)
            {
                List<Item> itemsList = _ctx.Items.Where(x => x.Code == "80" || x.Code == "81").ToList();
                foreach (string s in SiteIdList)
                {
                    Invoice invoice = new Invoice();
                    decimal? totalamount = 0;
                    List<Invoiceitem> BothInvoiceItem = new List<Invoiceitem>();
                    var SmsSummaryList = _ctx.SmsSummaries.Where(x => x.SiteId == s).ToList();
                    foreach (var SmsSummary in SmsSummaryList)
                    {
                       
                        var GetSmsSummaryItemList = itemsList.Where(x => x.Code.Equals("80")).FirstOrDefault();
                        Invoiceitem SmsSummaryinvoiceitem = new Invoiceitem();
                        string SmsSummaryParseDate = null;
                        SmsSummaryParseDate = SmsSummary.BillingMonth;
                        var SmsSummaryMonth = DateTime.Parse(SmsSummaryParseDate.ToString());

                        SmsSummaryinvoiceitem.Itemcode = GetSmsSummaryItemList.Code;
                        SmsSummaryinvoiceitem.Quantity = SmsSummary.Units;
                        SmsSummaryinvoiceitem.Unitpriceextax = GetSmsSummaryItemList.Unitpriceextax;
                        SmsSummaryinvoiceitem.Linetotalextax = SmsSummary.Amount;
                        SmsSummaryinvoiceitem.Itemdescription = "SMS Messaging Charges " + "(" + SmsSummaryinvoiceitem.Quantity + " Messages @16c per message " + SmsSummaryMonth.ToString("MMMM yyyy") + ")";
                        SmsSummaryinvoiceitem.Linetype = 1;
                        totalamount = totalamount + SmsSummary.Amount;
                        BothInvoiceItem.Add(SmsSummaryinvoiceitem);
                    }
                    var OnlyOnlineBookingList = _ctx.OnlineBookings.Where(x => x.SiteId == s).ToList();
                    foreach (var onlineBooking in OnlyOnlineBookingList)
                    { 
                        var GetOnlineBookingItemList = itemsList.Where(x => x.Code.Equals("81")).FirstOrDefault();
                        Invoiceitem OnlineBookinginvoiceitem = new Invoiceitem();
                        string ParseDate = null;
                        ParseDate = onlineBooking.BillingMonth;
                        var OnlineBillingMonth = DateTime.Parse(ParseDate.ToString());

                        OnlineBookinginvoiceitem.Itemcode = GetOnlineBookingItemList.Code;
                        OnlineBookinginvoiceitem.Quantity = onlineBooking.Count;
                        OnlineBookinginvoiceitem.Unitpriceextax = GetOnlineBookingItemList.Unitpriceextax;
                        OnlineBookinginvoiceitem.Linetotalextax = onlineBooking.Amount;
                        OnlineBookinginvoiceitem.Itemdescription = "Online Bookings (" + OnlineBookinginvoiceitem.Quantity + " Doctors for " + OnlineBillingMonth.ToString("MMMM yyyy") + ")";
                        OnlineBookinginvoiceitem.Linetype = 1;
                        totalamount = totalamount + onlineBooking.Amount;
                        BothInvoiceItem.Add(OnlineBookinginvoiceitem);
                    }
                    invoice.SiteId =s;
                    Site site = GetSiteRepository().Get(s);
                    if (site != null)
                    {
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
                        if (totalamount >= 20)
                        {
                            invoice.invoiceItemList = BothInvoiceItem;
                            invoice.Invoicetotalexgst = (decimal)totalamount;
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
                            this.SmsSummaryUpdateInvoice(s, dbInvoice.Invoicenumber);
                            this.OnlineBookingUpdateInvoice(s, dbInvoice.Invoicenumber);
                        }
                    }
                }
            
            }
        }
        private void SiteUpdate(Site site)
        {
            site.Lastupdatedate = LocalDateTime.FromDateTime(DateTime.Now);
            GetSiteRepository().Update(site);
        }

        private void OnlineBookingUpdateInvoice(string siteId, string invoicenumber)
        {
            string query = string.Format("UPDATE online_booking SET invoice='{1}' WHERE site_id='{0}'", siteId, invoicenumber);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        private void SmsSummaryUpdateInvoice(string siteId, string invoicenumber)
        {
            string query = string.Format("UPDATE sms_summary SET invoice_number='{1}' WHERE site_id='{0}'", siteId, invoicenumber);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        public Invoice CreateInvoice(Invoice invoice)
        {
            string query = String.Format("SELECT * FROM Setting where next_invoicenumber =(Select Max(next_invoicenumber) from Setting)");
            Setting setting = this._ctx.Settings.FromSqlRaw(query).FirstOrDefault();
            if (invoice.Invoicenumber == null)
            {
                invoice.Invoicenumber = setting.NextInvoicenumber;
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
                setting1.NextInvoicenumber = output;
            }
            setting1.NextSiteId = "";
            setting1.InvoicenumberPrefix = "";
            GetSettingRepository().Create(setting1);

            invoice.Invoicedate = LocalDateTime.FromDateTime(DateTime.Now);
            invoice.Issuedate = LocalDateTime.FromDateTime(DateTime.Now);
            invoice.Outstandingamount = invoice.Invoicetotalinclgst - invoice.Paidamount;
            invoice.Status = 0;
            invoice.Currency = "$";
            GetInvoiceRepository().Create(invoice);
            Console.WriteLine(invoice.Invoicenumber);
            if (invoice.invoiceItemList != null)
            {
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
                        invoiceitem1.Unitpriceinctax = ((invoiceitem.Unitpriceextax * 10) / 100) + invoiceitem.Unitpriceextax;
                        invoiceitem1.Linetotalinctax = invoiceitem.Quantity * invoiceitem1.Unitpriceinctax;
                        GetInvoiceItemRepository().Create(invoiceitem1);
                    }
                }
            }
            return invoice;
        }
    }
}
