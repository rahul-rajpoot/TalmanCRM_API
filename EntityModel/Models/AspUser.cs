using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class AspUser
{
    public int RecNo { get; set; }

    public int? ClientRecNo { get; set; }

    public int? ContractRecNo { get; set; }

    public string? PersonName { get; set; }

    public string? LoginId { get; set; }

    public string? Email { get; set; }

    public string? Status { get; set; }

    public DateTime? DateAdded { get; set; }

    public int? AddedBy { get; set; }

    public string? InvoiceNumber { get; set; }

    public DateTime? DateDeleted { get; set; }

    public int? DeletedBy { get; set; }

    public int? CreditNoteNumber { get; set; }
}
