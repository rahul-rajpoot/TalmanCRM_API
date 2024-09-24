using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Invoice
{
    public string InvoiceNumber { get; set; } = null!;

    public DateTime IssueDate { get; set; }

    public DateTime InvoiceDate { get; set; }

    public DateTime DueDate { get; set; }

    public int? SrRecNo { get; set; }

    public int? CuRecNo { get; set; }

    public int? QuoteRecNo { get; set; }

    public int Status { get; set; }

    public string Currency { get; set; } = null!;

    public decimal InvoiceTotalExGst { get; set; }

    public decimal InvoiceGst { get; set; }

    public decimal InvoiceTotalInclGst { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal TotalCreditAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public string? BillBuildingName { get; set; }

    public string? BillStreetName { get; set; }

    public string? BillState { get; set; }

    public string? BillPostcode { get; set; }

    public string? BillCountry { get; set; }

    public string? BillEmail { get; set; }

    public string? BillPhone { get; set; }

    public string? BillFax { get; set; }

    public string? InvoiceType { get; set; }
}
