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
    public class PaymentListHelper : ListHelper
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
        public string? QuickSearch { get; set; }
    }
}
