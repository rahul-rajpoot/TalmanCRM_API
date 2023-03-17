using System;
using System.Collections.Generic;

namespace MediflexWebApi.Models
{
    public partial class InvoicePayment
    {
        public int Recno { get; set; }
        public int PaymentRecno { get; set; }
        public string Invoicenumber { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime? DateApplied { get; set; }
        public long? Appliedby { get; set; }
    }
}
