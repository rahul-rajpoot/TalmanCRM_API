using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class ModStatusHistoryListHelper : ListHelper
    {
        public int ShRecno { get; set; }

        public int ShMorecno { get; set; }

        public string ShOldstat { get; set; } = null!;

        public string ShNewstat { get; set; } = null!;

        public string ShCat { get; set; } = null!;

        public string ShNotes { get; set; } = null!;

        public DateTime ShChgdate { get; set; }

        public DateTime ShDate { get; set; }

        public int ShAsgsfrn { get; set; }

        public string ShUplogin { get; set; } = null!;

        public int ShUpsfrn { get; set; }

        public int ShCrsfrn { get; set; }

        public DateTime ShCrdate { get; set; }

        public DateTime ShUpdate { get; set; }

        public string ShCrlogin { get; set; } = null!;

        public string QuickSearch { get; set; }
    }
}
