using System;
using System.Collections.Generic;

namespace MediflexWebApi.Models
{
    public partial class Setting
    {
        public int Recno { get; set; }
        public string NextSiteId { get; set; } = null!;
        public string NextInvoicenumber { get; set; } = null!;
        public string? InvoicenumberPrefix { get; set; }
    }
}
