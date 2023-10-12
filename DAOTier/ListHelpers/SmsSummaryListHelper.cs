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
    public class SmsSummaryListHelper : ListHelper
    {
        public int RecNo { get; set; }
        public string? AccountName { get; set; }
        public string? Account { get; set; }
        public int? Outbound { get; set; }
        public int? Inbound { get; set; }
        public int? Units { get; set; }
        public string? SiteId { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? ImportDate { get; set; }
        public string? QuickSearch { get; set; }
        public string ? BillingMonth { get; set; }
        public bool? isOnlyInvoiced { get; set; }
        public bool? isOnlyUninvoiced { get; set; }
        public int? invStatus { get; set; }
    }
}
