using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Payment
    {
        public int Recno { get; set; }
        public decimal Amount { get; set; }
        public LocalDateTime? Paymentdate { get; set; }
        public string? Paymentmethod { get; set; }
        public long? Paidstatusrecordedby { get; set; }
        public LocalDateTime? Paidstatusrecordedon { get; set; }
        public long? Remmitanceclaimedby { get; set; }
        public LocalDateTime? Remmitanceclaimedon { get; set; }
        public string? Comments { get; set; }
        public string? Referencenumber { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? SiteId { get; set; }
    }
}
