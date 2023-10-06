using DAOTeir.ListHelpers;
using NodaTime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListHelpers
{
    public class SiteListHelper : ListHelper
    {
        public string SiteId { get; set; }
        public string PracticeName { get; set; }
        public string Company { get; set; }
        public string? Abn { get; set; }
        public int Status { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Postcode { get; set; }
        public string Country { get; set; }
        public string BillEmail { get; set; }
        public string PracticeEmail { get; set; }
        public string? MediflexVersion { get; set; }
        public string? MediflexSetupDate { get; set; }
        //public LocalDateTime? MediflexSetupDate { get; set; }
        public BitArray Gstapplicable { get; set; }
        public int BillingLicenseCount { get; set; }

        public string? BillingMaintenanceExpiry { get; set; }
        //public LocalDateTime BillingMaintenanceExpiry { get; set; }
        public decimal BillingMaintenanceFeeExtax { get; set; }

        public string? ClinicalSubscriptionStartDate { get; set; }
        //public LocalDateTime? ClinicalSubscriptionStartDate { get; set; }
        public int? ClinicalLicenseCount { get; set; }

        public string? ClinicalSubscriptionExpiry { get; set; }
        //public LocalDateTime? ClinicalSubscriptionExpiry { get; set; }
        public decimal? ClinicalSubscriptionFeeExtax { get; set; }
        public LocalDateTime? DeactivationDate { get; set; }
        public string? DeactivationReason { get; set; }
        public string? Notes { get; set; }
        public int PaymentTermsIndays { get; set; }
        public LocalDateTime Lastupdatedate { get; set; }
        public string? QuickSearch { get; set; }
        public string? BillingMonth { get; set; }
        public int SiteStatus { get; set; }
        public bool? IsOnlyInActive { get; set; }
        public bool? IsOnlyActive { get; set;}
        public bool? IncludeInactive { get; set; }

        internal string? Phone { get; set; }
    }
}
