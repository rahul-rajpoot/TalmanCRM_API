using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SmsSummary
    {
        public int RecNo { get; set; }
        public string? AccountName { get; set; }
        public string? Account { get; set; }
        public int? Outbound { get; set; }
        public int? Inbound { get; set; }
        public int? Units { get; set; }
        public string? SiteId { get; set; }
        public string? InvoiceNumber { get; set; }
        public LocalDateTime BillingDateFrom { get; set; }
        public LocalDateTime BillingDateTo { get; set; }
        public LocalDateTime ImportDate { get; set; }
    }
}
