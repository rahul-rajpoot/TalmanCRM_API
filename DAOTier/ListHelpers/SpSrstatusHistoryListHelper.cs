using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class SpSrstatusHistoryListHelper : ListHelper
    {
        public int SsRecno { get; set; }

        public int SsSrrecno { get; set; }

        public string SsOldstat { get; set; } = null!;

        public string SsNewstat { get; set; } = null!;

        public DateTime SsCrdate { get; set; }

        public DateTime SsUpdate { get; set; }

        public string SsUplogin { get; set; } = null!;

        public string SsCrlogin { get; set; } = null!;
    }
}
