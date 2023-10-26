using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Site
    {
        public string SiteId { get; set; } = null!;
        public string PracticeName { get; set; } = null!;
        public string Company { get; set; } = null!;
        public string? Abn { get; set; }
        /// <summary>
        /// 0:Setting-up, 1:Active, 3:Inactive, 4:Subcription Cancelled
        /// </summary>
        public int? Status { get; set; }
        public string AddressLine1 { get; set; } = null!;
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = null!;
        public string? State { get; set; }
        public string Postcode { get; set; } = null!;
        public string? Country { get; set; }
        public string BillEmail { get; set; } = null!;
        public string? MediflexVersion { get; set; }
        public LocalDateTime? MediflexSetupDate { get; set; }
        public int? BillingLicenseCount { get; set; }
        public LocalDateTime? BillingMaintenanceExpiry { get; set; }
        public LocalDateTime? ClinicalSubscriptionStartDate { get; set; }
        public int? ClinicalLicenseCount { get; set; }
        public LocalDateTime? ClinicalSubscriptionExpiry { get; set; }
        public decimal? ClinicalSubscriptionFeeExtax { get; set; }
        public LocalDateTime? DeactivationDate { get; set; }
        public string? DeactivationReason { get; set; }
        public string? Notes { get; set; }
        public int? PaymentTermsIndays { get; set; }
        public LocalDateTime Lastupdatedate { get; set; }
        public decimal? BillingMaintenanceFeePerlicenseExtax { get; set; }
        public decimal? ClinicalSubscriptionFeePerlicenseExtax { get; set; }
        public int? Gstapplicable { get; set; }
        public long? VdfLicense { get; set; }
        public long? VdfSerialNo { get; set; }
        public string? VdfLicenseKey { get; set; }
        public LocalDateTime? VdfLicenseExpiry { get; set; }
        public string? PracticeEmail { get; set; }
        public int? MediflexDayExtend { get; set; }
        public string? MediflexDayReason { get; set; }
        public int? ClinicalDayExtend { get; set; }
        public string? ClinicalDayReason { get; set; }
        public decimal? CreditTo { get; set; }
        public decimal? LeftTo { get; set; }
        public LocalDateTime? SubcriptionCancelledDate { get; set; }
        public string? SubcriptionCancelledReason { get; set; }
        public LocalDateTime? ExtensionDateMediflexCore { get; set; }
        public LocalDateTime? ExtensionDateClinical { get; set; }
        public bool? MediflexCoreFlag { get; set; }
        public bool? ClinicalFlag { get; set; }
        public decimal? BillingMaintenanceFeeExtax { get; set; }
        public decimal? BillingMaintenanceBaseFeeExtax { get; set; }
    }
}
