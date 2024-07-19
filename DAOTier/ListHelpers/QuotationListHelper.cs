using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class QuotationListHelper : ListHelper
    {
        public int RecNo { get; set; }

        public int? CuRecNo { get; set; }

        public int? CuCtRecno { get; set; }

        public string? QuoteNo { get; set; }

        public DateTime? QuotationDate { get; set; }

        public int? CreatedBy { get; set; }

        public int? ReviewBy { get; set; }

        public DateTime? ReviewDate { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public decimal? Charges { get; set; }

        public int? DeliveryDays { get; set; }

        public int? Status { get; set; }

        public int? SrRecno { get; set; }

        public int? MoRecno { get; set; }
        public string QuickSearch { get; set; }
    }
}
