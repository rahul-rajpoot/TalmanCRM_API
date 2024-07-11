using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class AttachmentListHelper : ListHelper
    {
        public int AtRecno { get; set; }

        public string AtDesc { get; set; } = null!;

        public int AtMorecno { get; set; }

        public int AtSrrecno { get; set; }

        public string AtItemid { get; set; } = null!;

        public string AtFname { get; set; } = null!;

        public DateTime AtDate { get; set; }

        public DateTime AtChgdate { get; set; }

        public DateTime AtCrdate { get; set; }

        public DateTime AtUpdate { get; set; }

        public int AtCrsfrn { get; set; }

        public string AtUplogin { get; set; } = null!;

        public int AtUpsfrn { get; set; }

        public string AtCrlogin { get; set; } = null!;

        public string QuickSearch { get; set; }
    }
}
