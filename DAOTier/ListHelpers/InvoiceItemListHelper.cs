using DAOTeir.ListHelpers;
using NodaTime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListHelpers
{
    public class InvoiceItemListHelper : ListHelper
    {
        public int Recno { get; set; }
        public string Invoicenumber { get; set; }
        public int Linetype { get; set; }
        public string Itemcode { get; set; }
        public string? Itemdescription { get; set; }
        public decimal? Unitpriceextax { get; set; }
        public int? Quantity { get; set; }
        public decimal? Linetotalextax { get; set; }
        public string? QuickSearch { get; set; }
    }
}
