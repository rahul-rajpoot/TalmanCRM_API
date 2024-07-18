using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Quotation
{
    public int RecNo { get; set; }

    public int? Client { get; set; }

    public string? ClientContact { get; set; }

    public string? QuoteNo { get; set; }

    public DateTime? QuotationDate { get; set; }

    public int? CreatedBy { get; set; }

    public int? ReviewBy { get; set; }

    public DateTime? ReviewDate { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public decimal? Charges { get; set; }

    public int? DeliveryDay { get; set; }

    public string? Status { get; set; }

    public int? SrRecNo { get; set; }

    public int? ModRecNo { get; set; }
}
