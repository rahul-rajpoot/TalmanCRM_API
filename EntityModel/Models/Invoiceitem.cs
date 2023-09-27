using System;
using System.Collections.Generic;

namespace EntityModel.Models
{
    public partial class Invoiceitem
    {
        public int Recno { get; set; }
        public string Invoicenumber { get; set; } = null!;
        public int Linetype { get; set; }
        public string Itemcode { get; set; } = null!;
        public string? Itemdescription { get; set; }
        public decimal? Unitpriceextax { get; set; }
        public int? Quantity { get; set; }
        public decimal? Linetotalextax { get; set; }
        public decimal? Unitpriceinctax { get; set; }
        public decimal? Linetotalinctax { get; set; }
    }
}
