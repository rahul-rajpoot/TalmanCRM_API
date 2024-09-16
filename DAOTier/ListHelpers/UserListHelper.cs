using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class UserListHelper : ListHelper
    {
        public string UtName { get; set; } = null!;

        public decimal UtSeq { get; set; }

        public string UtCode { get; set; } = null!;

        public string UtDesc { get; set; } = null!;

        public decimal UtValue1 { get; set; }

        public decimal UtValue2 { get; set; }

        public string UtText1 { get; set; } = null!;

        public string UtText2 { get; set; } = null!;

        public string UtText3 { get; set; } = null!;

        public string UtText4 { get; set; } = null!;

        public string UtDocode { get; set; } = null!;

        public decimal UtValue3 { get; set; }

        public decimal UtValue4 { get; set; }

        public DateTime UtChgdate { get; set; }

        public string UtChguser { get; set; } = null!;

        public string UtMemo1 { get; set; } = null!;

        public string UtMemo2 { get; set; } = null!;

        public string UtMemo3 { get; set; } = null!;

        public string UtMemo4 { get; set; } = null!;

        public int UtRecno { get; set; }

        public string UtUplogin { get; set; } = null!;

        public int UtUpsfrn { get; set; }

        public int UtCrsfrn { get; set; }

        public DateTime UtUpdate { get; set; }

        public DateTime UtCrdate { get; set; }

        public string UtCrlogin { get; set; } = null!;
        public int? UtType { get; set; }

        public string? UtStatus { get; set; }
        public string QuickSearch { get; set; }
    }
}
