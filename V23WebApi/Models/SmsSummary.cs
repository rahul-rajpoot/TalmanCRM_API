using System;
using System.Collections.Generic;

namespace MediflexWebApi.Models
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
        public DateTime BillingDateFrom { get; set; }
        public DateTime BillingDateTo { get; set; }
        public DateTime ImportDate { get; set; }
    }
}
