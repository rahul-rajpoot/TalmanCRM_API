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
    public class OnlineBookingListHelper : ListHelper
    {
        public int RecNo { get; set; }
        public string? SiteId { get; set; }
        public string? BillingMonth { get; set; }
        //public LocalDateTime? ImportDate { get; set; }
        public string? ImportDate { get; set; }
        public int? Count { get; set; }
        public bool? IsInvoice { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? QuickSearch { get; set; }
        public bool? isOnlyInvoiced { get; set; }
        public bool? isOnlyUninvoiced { get; set; }
        public int? invStatus { get; set; }
    }
}
