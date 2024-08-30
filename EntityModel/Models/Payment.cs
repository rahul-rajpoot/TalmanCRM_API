using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Payment
{
    public int RecNo { get; set; }

    public decimal? Amount { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? PaymentMethod { get; set; }

    public int? PaidStatusRecordedBy { get; set; }

    public DateTime? PaidStatusRecordedOn { get; set; }

    public string? Comments { get; set; }

    public int ClientRecNo { get; set; }

    public decimal? Total { get; set; }

    public decimal? TotalAmountPay { get; set; }

    public int? Status { get; set; }

    public decimal? TotalAmtAllocated { get; set; }

    public DateTime? LastAllocatedDate { get; set; }
}
