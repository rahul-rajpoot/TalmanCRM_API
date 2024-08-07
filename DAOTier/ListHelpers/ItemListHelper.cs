using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class ItemListHelper : ListHelper
    {
        public int RecNo { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Unitpriceextax { get; set; }
        public int Status { get; set; }
        public string? QuickSearch { get; set; }
    }
}
