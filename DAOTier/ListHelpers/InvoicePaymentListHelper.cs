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
    public class InvoicePaymentListHelper : ListHelper
    {
        public int Recno { get; set; }
        public int PaymentRecno { get; set; }
        public string Invoicenumber { get; set; }
        public decimal Amount { get; set; }
        public LocalDateTime? DateApplied { get; set; }
        public long? Appliedby { get; set; }
        public string? QuickSearch { get; set; }
        public LocalDateTime? Paymentdate { get; set; }
        public string? Timeapplied { get; set; }

    }
}
