using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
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
        public decimal? Amount { get; set; }
        /// <summary>
        /// 1.Delete
        /// </summary>
        public int? Status { get; set; }
        public string? Invoice { get; set; }
        [NotMapped]
        public bool? isOnlyInvoiced { get; set; }
        [NotMapped]
        public bool? isOnlyUninvoiced { get; set; }
        [NotMapped]
        public int? invStatus { get; set; }
    }
}
