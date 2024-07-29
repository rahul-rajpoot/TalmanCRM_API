using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class QuoteAuditLog
{
    public int RecNo { get; set; }

    public int? QuoteRecNo { get; set; }

    public int? Action { get; set; }

    public string? Message { get; set; }

    public int? ActionBy { get; set; }

    public DateTime? ActionDateTime { get; set; }
}
