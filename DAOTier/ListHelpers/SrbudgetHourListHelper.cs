using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class SrbudgetHourListHelper : ListHelper
    {
        public int SbRecno { get; set; }

        public int SbSrrecno { get; set; }

        public string SbType { get; set; } = null!;

        public decimal SbHours { get; set; }

        public DateTime SbUpdate { get; set; }

        public string SbUplogin { get; set; } = null!;

        public DateTime SbCrdate { get; set; }

        public string SbCrlogin { get; set; } = null!;

        public int SbCrsfrn { get; set; }

        public int SbUpsfrn { get; set; }

        public virtual SpSupportRequest SbSrrecnoNavigation { get; set; } = null!;

        public string QuickSearch { get; set; }
    }
}
