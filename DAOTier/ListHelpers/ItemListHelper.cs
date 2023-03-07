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
    public class ItemListHelper : ListHelper
    {
        public int Recno { get; set; }
        public string Code { get; set; } 
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Unitpriceextax { get; set; }
        public int Status { get; set; }
        public string? QuickSearch { get; set; }
    }
}
