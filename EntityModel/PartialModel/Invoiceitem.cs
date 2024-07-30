using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class InvoiceItem
    {
        [NotMapped]
        public string? ItemName { get; set; }
    }
}
