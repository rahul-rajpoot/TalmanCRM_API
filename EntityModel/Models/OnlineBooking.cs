using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class OnlineBooking
    {
        public int RecNo { get; set; }
        public string? SiteId { get; set; }
        public string? BillingMonth { get; set; }
        public LocalDateTime? ImportDate { get; set; }
        public int? Count { get; set; }
        public bool? IsInvoice { get; set; }
        public decimal? Amount { get; set; }
    }
}
