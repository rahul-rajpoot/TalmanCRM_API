using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class InvoicePayment
{
    public int RecNo { get; set; }

    public int PaymentRecno { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public DateTime? DateApplied { get; set; }

    public decimal? InvoiceTotal { get; set; }

    public decimal? OutstandingAmount { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public decimal? PaymentAmount { get; set; }

    public int? Appliedby { get; set; }

    public DateTime? Paymentdate { get; set; }
}
