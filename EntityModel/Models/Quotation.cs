using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Quotation
{
    public int RecNo { get; set; }

    public int? CuRecNo { get; set; }

    public int? CuCtRecno { get; set; }

    public string? QuoteNo { get; set; }

    public DateTime? QuotationDate { get; set; }

    public int? CreatedBy { get; set; }

    public int? ReviewBy { get; set; }

    public DateTime? ReviewDate { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public decimal? Charges { get; set; }

    public int? DeliveryDays { get; set; }

    public int? Status { get; set; }

    public int? SrRecno { get; set; }

    public int? MoRecno { get; set; }

    public DateTime? SendDate { get; set; }

    public int? ApprovedBy { get; set; }

    public DateTime? ApprovedOn { get; set; }

    public int? ResponceRecordedBy { get; set; }

    public DateTime? ResponceRecordedOn { get; set; }

    public string? Notes { get; set; }

    public int? FinalizedBy { get; set; }

    public DateTime? FinalizedOn { get; set; }
}
