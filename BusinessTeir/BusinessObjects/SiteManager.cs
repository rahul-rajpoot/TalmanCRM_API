using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.Text.RegularExpressions;

namespace BusinessTeir.BusinessObjects
{
    public class SiteManager : RootManager
    {
        public SiteManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public SiteListEnvelope GetListEnvelope(SiteListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SiteListHelper();
            }
            return GetSiteRepository().GetListEnvelope(listHelper);
        }

        public Site Get(string siteId)
        {
            int mediLeftDays = 0;
            int clinicalLeftDays = 0;
            DateTime currentDate = DateTime.Now;
            Site site = GetSiteRepository().Get(siteId);
            if (site.MediflexDayExtend != 0 && site.MediflexDayExtend != null && site.BillingMaintenanceExpiry != null)
            {
                string MediflexDate = (site.BillingMaintenanceExpiry).ToString();
                DateTime MediflexParseDate = DateTime.Parse(MediflexDate);
                string newdate = MediflexParseDate.ToString("dd/MMM/yyyy");
                if(site.BillingMaintenanceExpiry < LocalDateTime.FromDateTime(currentDate))
                {
                    TimeSpan MediflexDiff = MediflexParseDate.AddDays((int)site.MediflexDayExtend) - currentDate;
                    mediLeftDays = (int)(MediflexDiff).TotalDays;
                    site.ExtendMediflexNote = "Extension provided to this site is " + site.MediflexDayExtend + " days for mediflex maintenance license from " + newdate + ", "+ mediLeftDays + " days left from the extension.";
                }
                else
                {
                    site.ExtendMediflexNote = "Extension provided to this site is " + site.MediflexDayExtend + " days for mediflex maintenance license from "+ newdate +".";
                }
            }
            if (site.ClinicalDayExtend != 0 && site.ClinicalDayExtend != null && site.ClinicalSubscriptionExpiry != null)
            {
                string ClinicalDate = (site.ClinicalSubscriptionExpiry).ToString();
                DateTime ClinicalParseDate = DateTime.Parse(ClinicalDate);
                string newDate = ClinicalParseDate.ToString("dd/MMM/yyyy");
                if (site.BillingMaintenanceExpiry < LocalDateTime.FromDateTime(currentDate))
                {
                    TimeSpan ClinicalDiff = ClinicalParseDate.AddDays((int)site.ClinicalDayExtend) - currentDate;
                    clinicalLeftDays = (int)(ClinicalDiff).TotalDays;
                    site.ExtendClinicalNote = "Extension provided to this site is " + site.ClinicalDayExtend + " days for clinical license from " + newDate +", "+ clinicalLeftDays + " days left from the extension.";
                }
                else
                {
                    site.ExtendClinicalNote = "Extension provided to this site is " + site.ClinicalDayExtend + " days for mediflex maintenance license from " + newDate + ".";
                }
            }
            List<SmsSummary> summary = this._ctx.SmsSummaries.Where(x => x.SiteId.Equals(site.SiteId) && x.InvoiceNumber == null).ToList();
            site.SmsSummaryOustandingNote = 0;
            if (summary.Count > 0)
            {
                foreach (SmsSummary summaryItem in summary)
                {

                    site.SmsSummaryOustandingNote = (site.SmsSummaryOustandingNote + summaryItem.Amount );
                }
            }
            List<OnlineBooking> onlineBooking = this._ctx.OnlineBookings.Where(x => x.SiteId.Equals(site.SiteId) && x.Invoice == null && x.Status == 0).ToList();
            site.OnlineBookingOustandingNote = 0;
            if (onlineBooking.Count > 0)
            {
                foreach (OnlineBooking item in onlineBooking)
                {

                    site.OnlineBookingOustandingNote = (site.OnlineBookingOustandingNote + item.Amount);
                }
            }
            List<Invoice> invoices = this._ctx.Invoices.Where(x => x.SiteId.Equals(siteId)).ToList();
            site.TotalInvoiceAmt = 0;
            site.TotalPaidAmt = 0;
            site.TotalOutstanding = 0;

            if (invoices.Count > 0)
            {
                foreach (Invoice item in invoices)
                {
                    site.TotalInvoiceAmt = site.TotalInvoiceAmt + (item.Invoicetotalinclgst == null ? 0 : item.Invoicetotalinclgst);
                    site.TotalPaidAmt = site.TotalPaidAmt + (item.Paidamount == null ? 0 : item.Paidamount);
                    site.TotalOutstanding = site.TotalOutstanding + (item.Outstandingamount == null ? 0 : item.Outstandingamount);
                }
            }
            List<Payment> payments = this._ctx.Payments.Where(x => x.SiteId.Equals(siteId) && x.Status.Equals(0)).ToList();
            site.TotalPaymentAmt = 0;
            if (invoices.Count > 0)
            {
                foreach (Payment list in payments)
                {
                    site.TotalPaymentAmt = site.TotalPaymentAmt + (list.Amount == null ? 0 : list.Amount);
                }
            }
                return site;
        }
        public void Create(Site site)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = String.Format("SELECT * FROM Setting where next_site_id =(Select Max(next_site_id) from Setting)");
                    Setting setting = this._ctx.Settings.FromSqlRaw(query).FirstOrDefault();
                    if (site.SiteId == null)
                    {
                        site.SiteId = setting.NextSiteId;
                    }
                    Setting setting1 = new Setting();
                    string input = setting.NextSiteId;
                    string pattern = @"\d+";
                    Match match = Regex.Match(input, pattern);
                    if (match.Success)
                    {
                        int num = int.Parse(match.Value);
                        num++;
                        string newNum = num.ToString("D5");
                        string output = Regex.Replace(input, pattern, newNum);
                        Console.WriteLine(output);
                        setting1.NextSiteId = output;
                    }

                    setting1.NextInvoicenumber = "";
                    GetSettingRepository().Create(setting1);

                    if (site.formattedVdfLicenseExpiry != null)
                    {
                        site.VdfLicenseExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedVdfLicenseExpiry);
                    }
                    if (site.formattedMediflexSetupDate != null)
                    {
                        site.MediflexSetupDate = LocalDateTime.FromDateTime((DateTime)site.formattedMediflexSetupDate);
                    }
                    if (site.formattedBillingMaintenanceExpiry != null)
                    {
                        site.BillingMaintenanceExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedBillingMaintenanceExpiry);
                    }
                    if (site.formattedClinicalSubscriptionStartDate != null)
                    {
                        site.ClinicalSubscriptionStartDate = LocalDateTime.FromDateTime((DateTime)site.formattedClinicalSubscriptionStartDate);
                    }
                    if (site.formattedClinicalSubscriptionExpiry != null)
                    {
                        site.ClinicalSubscriptionExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedClinicalSubscriptionExpiry);
                    }
                    site.Lastupdatedate = LocalDateTime.FromDateTime(DateTime.Now);
                    GetSiteRepository().Create(site);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Site. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(Site site)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    Site editSite = GetSiteRepository().Get(site.SiteId);
                    if (editSite != null)
                    {
                        site.MediflexCoreFlag = editSite.MediflexCoreFlag;
                        site.ClinicalFlag = editSite.ClinicalFlag;
                        site.DeactivationDate = editSite.DeactivationDate;
                        site.SubcriptionCancelledDate = editSite.SubcriptionCancelledDate;
                        site.ExtensionDateMediflexCore = editSite.ExtensionDateMediflexCore;
                        site.ExtensionDateClinical = editSite.ExtensionDateClinical;
                    }

                    if (site.formattedVdfLicenseExpiry != null)
                    {
                        site.VdfLicenseExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedVdfLicenseExpiry);
                    }
                    if (site.formattedMediflexSetupDate != null)
                    {
                        site.MediflexSetupDate = LocalDateTime.FromDateTime((DateTime)site.formattedMediflexSetupDate);
                    }
                    if (site.formattedBillingMaintenanceExpiry != null)
                    {
                        site.BillingMaintenanceExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedBillingMaintenanceExpiry);
                    }
                    if (site.formattedClinicalSubscriptionStartDate != null)
                    {
                        site.ClinicalSubscriptionStartDate = LocalDateTime.FromDateTime((DateTime)site.formattedClinicalSubscriptionStartDate);
                    }
                    if (site.formattedClinicalSubscriptionExpiry != null)
                    {
                        site.ClinicalSubscriptionExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedClinicalSubscriptionExpiry);
                    }

                    site.Lastupdatedate = LocalDateTime.FromDateTime(DateTime.Now);
                    GetSiteRepository().Update(site);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Site. Error: {0}", ex.Message));
                }
            }
        }

        public void ChangeStatus(string siteId, int status)
        {
            using (var dbContextTransaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSiteRepository().ChangeStatus(siteId, status);
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw new Exception("Problem while update Site status.");
                }
            }
        }
        public void RevokeMediflexCore(string siteId)
        {
            using (var dbContextTransaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSiteRepository().RevokeMediflexCore(siteId);
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw new Exception("Problem while update Site status.");
                }
            }
        }
        public void RevokeClinicalExtation(string siteId)
        {
            using (var dbContextTransaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSiteRepository().RevokeClinicalExtation(siteId);
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw new Exception("Problem while update Site status.");
                }
            }
        }
        public void CancelSubscription(Site site)
        {
            using (var dbContextTransaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSiteRepository().CancelSubscription(site);
                    Sitechangelog sitechangelog = new Sitechangelog();
                    sitechangelog.SiteId = (site.SiteId);
                    sitechangelog.ChangeFor = " ";
                    sitechangelog.ChangeType = "Subcription Cancelled";
                    sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                    sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                    sitechangelog.PreviousValue = FormattedStatus(site);
                    sitechangelog.NewValue = "Subcription Cancelled";
                    GetSiteChangeLogRepository().Create(sitechangelog);
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw new Exception("Problem while Cancelled Site subcription.");
                }
            }
        }
        private string FormattedStatus(Site site)
        {
            string ChangeStatus = null;
            if (site.Status == 0)
            {
                ChangeStatus = "Setting-up";
            }
            if (site.Status == 1)
            {
                ChangeStatus = "Active";
            }
            if (site.Status == 3)
            {
                ChangeStatus = "Inactive";
            }
            return ChangeStatus;
        }

        public void ChangeInActive(Site site)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSiteRepository().ChangeInActive(site);
                    this.InactiveChangeLog(site);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Updating Status of Site. Error: {0}", ex.Message));
                }
            }
        }

        private void InactiveChangeLog(Site site)
        {
            Sitechangelog sitechangelog = new Sitechangelog();
            sitechangelog.SiteId = (site.SiteId);
            sitechangelog.ChangeFor = " ";
            sitechangelog.ChangeType = "Inactive";
            sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
            sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
            sitechangelog.PreviousValue = "Active";
            sitechangelog.NewValue = "Inactive";
            GetSiteChangeLogRepository().Create(sitechangelog);
        }

        public void ChangeCreateSite(Site site)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    Site siteChangeLicense = this._ctx.Sites.AsNoTracking().FirstOrDefault(x => x.SiteId == site.SiteId);
                    if (site.formattedVdfLicenseExpiry != null)
                    {
                        site.VdfLicenseExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedVdfLicenseExpiry);
                    }
                    if (site.formattedMediflexSetupDate != null)
                    {
                        site.MediflexSetupDate = LocalDateTime.FromDateTime((DateTime)site.formattedMediflexSetupDate);
                    }
                    if (site.formattedBillingMaintenanceExpiry != null)
                    {
                        site.BillingMaintenanceExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedBillingMaintenanceExpiry);
                    }
                    if (site.formattedClinicalSubscriptionStartDate != null)
                    {
                        site.ClinicalSubscriptionStartDate = LocalDateTime.FromDateTime((DateTime)site.formattedClinicalSubscriptionStartDate);
                    }
                    if (site.formattedClinicalSubscriptionExpiry != null)
                    {
                        site.ClinicalSubscriptionExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedClinicalSubscriptionExpiry);
                    }
                   
                    if (siteChangeLicense.VdfLicense != site.VdfLicense)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "VDF";
                        sitechangelog.ChangeType = "License Count Change";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.VdfLicense).ToString();
                        sitechangelog.NewValue = (site.VdfLicense).ToString();
                        siteChangeLicense.VdfLicense= site.VdfLicense;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.VdfLicenseKey != site.VdfLicenseKey)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "VDF";
                        sitechangelog.ChangeType = "License Key Change";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.VdfLicenseKey) == null ? "0" : (siteChangeLicense.VdfLicenseKey).ToString();
                        sitechangelog.NewValue = (site.VdfLicenseKey).ToString();
                        siteChangeLicense.VdfLicenseKey= site.VdfLicenseKey;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.VdfSerialNo != site.VdfSerialNo)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "VDF";
                        sitechangelog.ChangeType = "Serial Number Change";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.VdfSerialNo).ToString();
                        sitechangelog.NewValue = (site.VdfSerialNo).ToString();
                        siteChangeLicense.VdfSerialNo= site.VdfSerialNo;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.VdfLicenseExpiry != site.VdfLicenseExpiry)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "VDF";
                        sitechangelog.ChangeType = "License Expiry";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.VdfLicenseExpiry).ToString();
                        sitechangelog.NewValue = (site.VdfLicenseExpiry).ToString();
                        siteChangeLicense.VdfLicenseExpiry= site.VdfLicenseExpiry;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.BillingLicenseCount != site.BillingLicenseCount)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Mediflex Core";
                        sitechangelog.ChangeType = "License Count Change";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.BillingLicenseCount).ToString();
                        sitechangelog.NewValue = (site.BillingLicenseCount).ToString();
                        siteChangeLicense.BillingLicenseCount= site.BillingLicenseCount;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.BillingMaintenanceFeePerlicenseExtax != site.BillingMaintenanceFeePerlicenseExtax)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Mediflex Core";
                        sitechangelog.ChangeType = "Fee Change";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.BillingMaintenanceFeePerlicenseExtax).ToString();
                        sitechangelog.NewValue = (site.BillingMaintenanceFeePerlicenseExtax).ToString();
                        siteChangeLicense.BillingMaintenanceFeePerlicenseExtax= site.BillingMaintenanceFeePerlicenseExtax;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.BillingMaintenanceBaseFeeExtax != site.BillingMaintenanceBaseFeeExtax)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Mediflex Core";
                        sitechangelog.ChangeType = "Base Fee Change";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.BillingMaintenanceBaseFeeExtax).ToString();
                        sitechangelog.NewValue = (site.BillingMaintenanceBaseFeeExtax).ToString();
                        siteChangeLicense.BillingMaintenanceBaseFeeExtax = site.BillingMaintenanceBaseFeeExtax;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.BillingMaintenanceExpiry != site.BillingMaintenanceExpiry)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Mediflex Core";
                        sitechangelog.ChangeType = "Billing Maintenance Expiry";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.BillingMaintenanceExpiry).ToString();
                        sitechangelog.NewValue = (site.BillingMaintenanceExpiry).ToString();
                        siteChangeLicense.BillingMaintenanceExpiry = site.BillingMaintenanceExpiry;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.ClinicalLicenseCount != site.ClinicalLicenseCount)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Clinical";
                        sitechangelog.ChangeType = "License Count Change";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.ClinicalLicenseCount).ToString();
                        sitechangelog.NewValue = (site.ClinicalLicenseCount).ToString();
                        siteChangeLicense.ClinicalLicenseCount= site.ClinicalLicenseCount;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.ClinicalSubscriptionFeePerlicenseExtax != site.ClinicalSubscriptionFeePerlicenseExtax)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Clinical";
                        sitechangelog.ChangeType = "Fee Change";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.ClinicalSubscriptionFeePerlicenseExtax).ToString();
                        sitechangelog.NewValue = (site.ClinicalSubscriptionFeePerlicenseExtax).ToString();
                        siteChangeLicense.ClinicalSubscriptionFeePerlicenseExtax= site.ClinicalSubscriptionFeePerlicenseExtax;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    if (siteChangeLicense.ClinicalSubscriptionExpiry != site.ClinicalSubscriptionExpiry)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Clinical";
                        sitechangelog.ChangeType = "Clinical Subscription Expiry";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.ClinicalSubscriptionExpiry).ToString();
                        sitechangelog.NewValue = (site.ClinicalSubscriptionExpiry).ToString();
                        siteChangeLicense.ClinicalSubscriptionExpiry = site.ClinicalSubscriptionExpiry;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }
                    siteChangeLicense.Lastupdatedate = LocalDateTime.FromDateTime(DateTime.Now);
                    int? ClinicalLicenseCount = siteChangeLicense.ClinicalLicenseCount == null ? 0 : siteChangeLicense.ClinicalLicenseCount;
                    decimal? ClinicalSubscriptionFeePerlicenseExtax =siteChangeLicense.ClinicalSubscriptionFeePerlicenseExtax == null ? 0 : siteChangeLicense.ClinicalSubscriptionFeePerlicenseExtax;
                    siteChangeLicense.BillingMaintenanceFeeExtax=  (siteChangeLicense.BillingLicenseCount==null?0: (siteChangeLicense.BillingLicenseCount - (siteChangeLicense.BillingLicenseCount == 1 ? 0 : 1))) * ((decimal)siteChangeLicense.BillingMaintenanceFeePerlicenseExtax==null?0: (decimal)siteChangeLicense.BillingMaintenanceFeePerlicenseExtax) + ((decimal)siteChangeLicense.BillingMaintenanceBaseFeeExtax == null ? 0 : (decimal)siteChangeLicense.BillingMaintenanceBaseFeeExtax);
                    siteChangeLicense.ClinicalSubscriptionFeeExtax = ClinicalLicenseCount* ClinicalSubscriptionFeePerlicenseExtax;
                    GetSiteRepository().Update(siteChangeLicense);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Site for Change License. Error: {0}", ex.Message));
                }
            }
        }
        public void AddLincenses(Site site)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    Site siteChangeLicense = this._ctx.Sites.AsNoTracking().FirstOrDefault(x => x.SiteId == site.SiteId);
                    if (site.formattedVdfLicenseExpiry != null)
                    {
                        site.VdfLicenseExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedVdfLicenseExpiry);
                    }
                    if (site.formattedMediflexSetupDate != null)
                    {
                        site.MediflexSetupDate = LocalDateTime.FromDateTime((DateTime)site.formattedMediflexSetupDate);
                    }
                    if (site.formattedBillingMaintenanceExpiry != null)
                    {
                        site.BillingMaintenanceExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedBillingMaintenanceExpiry);
                    }
                    if (site.formattedClinicalSubscriptionStartDate != null)
                    {
                        site.ClinicalSubscriptionStartDate = LocalDateTime.FromDateTime((DateTime)site.formattedClinicalSubscriptionStartDate);
                    }
                    if (site.formattedClinicalSubscriptionExpiry != null)
                    {
                        site.ClinicalSubscriptionExpiry = LocalDateTime.FromDateTime((DateTime)site.formattedClinicalSubscriptionExpiry);
                    }

                    if (siteChangeLicense.VdfLicense != site.VdfLicense)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "VDF";
                        sitechangelog.ChangeType = "Add License Count";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.VdfLicense).ToString();
                        sitechangelog.NewValue = (site.VdfLicense).ToString();
                        siteChangeLicense.VdfLicense = site.VdfLicense;
                        siteChangeLicense.VdfLicenseKey = site.VdfLicenseKey;
                        siteChangeLicense.VdfSerialNo = site.VdfSerialNo;
                        siteChangeLicense.VdfLicenseExpiry = site.VdfLicenseExpiry;
                        siteChangeLicense.BillingMaintenanceFeePerlicenseExtax = site.BillingMaintenanceFeePerlicenseExtax;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }

                    if (siteChangeLicense.BillingLicenseCount != site.BillingLicenseCount)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Mediflex Core";
                        sitechangelog.ChangeType = "Add License Count ";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.BillingLicenseCount).ToString();
                        sitechangelog.NewValue = (site.BillingLicenseCount).ToString();
                        siteChangeLicense.BillingLicenseCount = site.BillingLicenseCount;
                        siteChangeLicense.MediflexVersion = site.MediflexVersion;
                        siteChangeLicense.MediflexSetupDate = site.MediflexSetupDate;
                        siteChangeLicense.BillingMaintenanceExpiry = site.BillingMaintenanceExpiry;
                        siteChangeLicense.BillingMaintenanceFeePerlicenseExtax = site.BillingMaintenanceFeePerlicenseExtax;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }

                    if (siteChangeLicense.ClinicalLicenseCount != site.ClinicalLicenseCount)
                    {
                        Sitechangelog sitechangelog = new Sitechangelog();
                        sitechangelog.SiteId = (site.SiteId);
                        sitechangelog.ChangeFor = "Clinical";
                        sitechangelog.ChangeType = "Add License Count";
                        sitechangelog.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                        sitechangelog.Activityperformedby = this._signedInUserPrivilege.loginId;
                        sitechangelog.PreviousValue = (siteChangeLicense.ClinicalLicenseCount).ToString();
                        sitechangelog.NewValue = (site.ClinicalLicenseCount).ToString();
                        siteChangeLicense.ClinicalLicenseCount = site.ClinicalLicenseCount;
                        siteChangeLicense.ClinicalSubscriptionStartDate = site.ClinicalSubscriptionStartDate;
                        siteChangeLicense.ClinicalSubscriptionExpiry = site.ClinicalSubscriptionExpiry;
                        siteChangeLicense.ClinicalSubscriptionFeePerlicenseExtax = site.ClinicalSubscriptionFeePerlicenseExtax;
                        GetSiteChangeLogRepository().Create(sitechangelog);
                    }

                    siteChangeLicense.Lastupdatedate = LocalDateTime.FromDateTime(DateTime.Now);
                        siteChangeLicense.BillingMaintenanceFeeExtax = (siteChangeLicense.BillingLicenseCount == null ? 0 : siteChangeLicense.BillingLicenseCount) * ((decimal)siteChangeLicense.BillingMaintenanceFeePerlicenseExtax == null ? 0 : (decimal)siteChangeLicense.BillingMaintenanceFeePerlicenseExtax);
                        int? ClinicalLicenseCount = siteChangeLicense.ClinicalLicenseCount == null ? 0 : siteChangeLicense.ClinicalLicenseCount;
                        decimal? ClinicalSubscriptionFeePerlicenseExtax = siteChangeLicense.ClinicalSubscriptionFeePerlicenseExtax == null ? 0 : siteChangeLicense.ClinicalSubscriptionFeePerlicenseExtax;
                        siteChangeLicense.ClinicalSubscriptionFeeExtax = ClinicalLicenseCount * ClinicalSubscriptionFeePerlicenseExtax;
                    GetSiteRepository().Update(siteChangeLicense);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Site for Add License. Error: {0}", ex.Message));
                }
            }
        }
        public void onSaveGrantExtend(Site site)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    Site siteGrantTemp = this._ctx.Sites.AsNoTracking().FirstOrDefault(x => x.SiteId == site.SiteId);
                    if (siteGrantTemp != null)
                    {
                        if (site.MediflexDayExtend != 0)
                        {
                            Sitechangelog sitechangelog1 = new Sitechangelog();
                            sitechangelog1.SiteId = (site.SiteId);
                            sitechangelog1.ChangeFor = "Mediflex Core";
                            sitechangelog1.ChangeType = "Grant Temp Extension";
                            sitechangelog1.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                            sitechangelog1.Activityperformedby = this._signedInUserPrivilege.loginId;
                            sitechangelog1.PreviousValue = (siteGrantTemp.MediflexDayExtend).ToString();
                            sitechangelog1.NewValue = (site.MediflexDayExtend).ToString();
                            GetSiteChangeLogRepository().Create(sitechangelog1);
                            GetSiteRepository().onSaveMediflexExtend(site);
                        }
                        if (site.ClinicalDayExtend != 0)
                        {
                            Sitechangelog sitechangelog1 = new Sitechangelog();
                            sitechangelog1.SiteId = (site.SiteId);
                            sitechangelog1.ChangeFor = "Clinical";
                            sitechangelog1.ChangeType = "Grant Temp Extension";
                            sitechangelog1.ActionDate = LocalDateTime.FromDateTime(DateTime.Now);
                            sitechangelog1.Activityperformedby = this._signedInUserPrivilege.loginId;
                            sitechangelog1.PreviousValue = (siteGrantTemp.ClinicalDayExtend).ToString();
                            sitechangelog1.NewValue = (site.ClinicalDayExtend).ToString();
                            GetSiteChangeLogRepository().Create(sitechangelog1);
                            GetSiteRepository().onSaveClinicalExtend(site);
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Site for Change License. Error: {0}", ex.Message));
                }
            }
        }
    }
}
