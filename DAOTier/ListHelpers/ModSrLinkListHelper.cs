using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class ModSrLinkListHelper : ListHelper
    {
        public string MsMono { get; set; } = null!;

        public string MsSrno { get; set; } = null!;

        public DateTime MsChgdate { get; set; }

        public int MsRecno { get; set; }

        public string MsUplogin { get; set; } = null!;

        public int MsUpsfrn { get; set; }

        public DateTime MsUpdate { get; set; }

        public int MsCrsfrn { get; set; }

        public DateTime MsCrdate { get; set; }

        public string MsCrlogin { get; set; } = null!;

        public string QuickSearch { get; set; }
    }
}
