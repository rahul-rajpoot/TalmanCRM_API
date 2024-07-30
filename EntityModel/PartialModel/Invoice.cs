using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Invoice
    {
        [NotMapped]
        public List<InvoiceItem>? invoiceItemList { get; set; }
        [NotMapped]
        public DateTime FormattedInvoicedate { get; set; }
        [NotMapped]
        public DateTime FormattedDuedate { get; set; }
        [NotMapped]
        public string? AccountName { get; set; }
        //[NotMapped]
        //public List<Payment>? paymentList { get; set; }
        //[NotMapped]
        //public decimal Outstandamount { get; set; }
        [NotMapped]
        public decimal viewOutstandamount { get; set; }
        [NotMapped]
        public string? namewithsite { get; set; }
        [NotMapped]
        public decimal paymentAmount { get; set; }
        [NotMapped]
        public decimal? creditTo { get; set; }
        [NotMapped]
        public decimal? leftTo { get; set; }
    }
}
