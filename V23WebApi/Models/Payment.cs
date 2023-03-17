using System;
using System.Collections.Generic;

namespace MediflexWebApi.Models
{
    public partial class Payment
    {
        public int Recno { get; set; }
        public decimal Amount { get; set; }
        public DateTime? Paymentdate { get; set; }
        public string? Paymentmethod { get; set; }
        public long? Paidstatusrecordedby { get; set; }
        public DateTime? Paidstatusrecordedon { get; set; }
        public long? Remmitanceclaimedby { get; set; }
        public DateTime? Remmitanceclaimedon { get; set; }
        public string? Comments { get; set; }
        public string? Referencenumber { get; set; }
    }
}
