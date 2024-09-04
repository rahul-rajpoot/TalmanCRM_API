using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class InvoicePayment
    {
        [NotMapped]
        public string? ViewPaymentmethod { get; set; }

        [NotMapped]
        public decimal? totalpayment { get; set; }
    }
}