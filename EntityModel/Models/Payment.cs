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
        public string? Comments { get; set; }
        public string? Referencenumber { get; set; }
        public string SiteId { get; set; } = null!;
        public decimal? Total { get; set; }
        public decimal? TotalAmountPay { get; set; }
        public decimal? CreditTo { get; set; }
        public decimal? LeftTo { get; set; }
    }
}
