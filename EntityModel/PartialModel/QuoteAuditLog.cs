using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityModel.Models;

public partial class QuoteAuditLog
{
    [NotMapped]
    public string? ActionByName { get; set; }
}