using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Payment
    {
        [NotMapped]
        public DateTime FormattedPaymentDate { get; set; }
        [NotMapped]
        public List<Invoice>? invoiceItemList { get; set; }
        [NotMapped]
        public List<InvoicePayment>? invoicePaymentList { get; set; }
        [NotMapped]
        public string companyWithSiteId { get; set; }
        [NotMapped]
        public decimal? LeftTo { get; set; }
        [NotMapped] 
        public decimal? CreditTo { get; set; }
    }
}