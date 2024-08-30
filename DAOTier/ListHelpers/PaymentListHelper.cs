using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class PaymentListHelper : ListHelper
    {
        public int RecNo { get; set; }

        public decimal? Amount { get; set; }

        public DateTime? PaymentDate { get; set; }

        public int? PaidStatusRecordedBy { get; set; }

        public DateTime? PaidStatusRecordedOn { get; set; }

        public string? Comments { get; set; }

        public int ClientRecNo { get; set; }

        public decimal? Total { get; set; }

        public decimal? TotalAmountPay { get; set; }

        public int? Status { get; set; }

        public decimal? TotalAmtAllocated { get; set; }

        public DateTime? LastAllocatedDate { get; set; }

        public string QuickSearch { get; set; }
    }
}
