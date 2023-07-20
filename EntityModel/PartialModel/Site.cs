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

    }
}