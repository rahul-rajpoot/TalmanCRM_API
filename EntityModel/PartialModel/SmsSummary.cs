using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SmsSummary
    {
        [NotMapped]
        public string  accountNameWithoutSiteId { get; set; }
        [NotMapped]
        public string? FileContent { get; set; }
        [NotMapped]
        public DateTime FormattedBillingDateFrom { get; set; }
        [NotMapped]
        public DateTime FormattedBillingDateTo { get; set; }
        [NotMapped]
        public LocalDateTime InvoiceDate { get; set; }
        [NotMapped]
        public string? isBillingMonthAvial { get; set; }
        [NotMapped]
        public bool? isOnlyInvoiced { get; set; }
        [NotMapped]
        public bool? isOnlyUninvoiced { get; set; }
        [NotMapped]
        public int? invStatus { get; set; }
    }
}