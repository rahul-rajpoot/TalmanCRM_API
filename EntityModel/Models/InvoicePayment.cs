using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class InvoicePayment
    {
        public int Recno { get; set; }
        public int PaymentRecno { get; set; }
        public string Invoicenumber { get; set; } = null!;
        public LocalDateTime? DateApplied { get; set; }
        public decimal? InvoiceTotal { get; set; }
        public decimal? OutstandigAmount { get; set; }
        public LocalDateTime? InvoiceDate { get; set; }
        public decimal? PaymentAmount { get; set; }
        public string Appliedby { get; set; } = null!;
        public string? Timeapplied { get; set; }
        public LocalDateTime? Paymentdate { get; set; }
    }
}
