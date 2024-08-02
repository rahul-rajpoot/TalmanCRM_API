using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class InvoiceItemListHelper : ListHelper
    {
        public int RecNo { get; set; }

        public string InvoiceNumber { get; set; } = null!;

        public int LineType { get; set; }

        public string ItemCode { get; set; } = null!;

        public string? ItemDescription { get; set; }

        public decimal? UnitPriceExTax { get; set; }

        public int? Quantity { get; set; }

        public decimal? LineTotalExTax { get; set; }

        public decimal? UnitPriceIncTax { get; set; }

        public decimal? LineTotalIncTax { get; set; }
        public string? QuickSearch { get; set; }
    }
}
