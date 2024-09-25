using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class ReleaseSoftwareListHelper : ListHelper
    {
        public int RsRecno { get; set; }

        public int? RsMrrecno { get; set; }

        public string RsVersno { get; set; } = null!;

        public string RsFile { get; set; } = null!;

        public DateTime RsChgdate { get; set; }

        public int RsSmrecno { get; set; }

        public string RsNotes { get; set; } = null!;

        public string RsUplogin { get; set; } = null!;

        public int RsUpsfrn { get; set; }

        public int RsCrsfrn { get; set; }

        public DateTime RsCrdate { get; set; }

        public DateTime RsUpdate { get; set; }

        public string RsCrlogin { get; set; } = null!;

        public virtual SpMajorRelease RsMrrecnoNavigation { get; set; } = null!;

        public virtual SpSoftwareMaster RsSmrecnoNavigation { get; set; } = null!;
    }
}
