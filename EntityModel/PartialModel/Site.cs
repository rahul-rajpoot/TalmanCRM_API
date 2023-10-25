using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Site
    {
        [NotMapped]
        public decimal? BillingMaintenanceGST { get; set; }
        [NotMapped]
        public decimal? ClinicalSubscriptionGST { get; set; }
        [NotMapped]
        public DateTime? formattedVdfLicenseExpiry { get; set; }
        [NotMapped]
        public DateTime? formattedMediflexSetupDate { get; set; }
        [NotMapped]
        public DateTime? formattedBillingMaintenanceExpiry { get; set; }
        [NotMapped]
        public DateTime? formattedClinicalSubscriptionStartDate { get; set; }
        [NotMapped]
        public DateTime? formattedClinicalSubscriptionExpiry { get; set; }
        [NotMapped]
        public string GstBit { get; set; }
        [NotMapped]
        public string companyWithSiteId
        {
            get { return string.Format("{0} ({1})", this.Company, this.SiteId); }
        }
        [NotMapped]
        public string? ExtendMediflexNote { get; set; }
        [NotMapped]
        public string? ExtendClinicalNote { get; set; }

        [NotMapped]
        public decimal? SmsSummaryOustandingNote { get; set; }
        [NotMapped]
        public decimal? OnlineBookingOustandingNote { get; set; }
        [NotMapped]
        public bool? IsRevokeClinical { get; set; }
        [NotMapped]
        public bool? IsRevokeMedical { get; set; }
        [NotMapped]
        public decimal TotalInvoiceAmt { get; set; }
        [NotMapped]
        public decimal TotalPaidAmt { get; set; }
        [NotMapped]
        public decimal TotalOutstanding { get; set; }
        [NotMapped]
        public decimal TotalPaymentAmt { get; set; }
        [NotMapped]
        public decimal BillingMaintenanceBaseFeeExtax { get; set; }

    }
}