using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class ApplicationListHelper : ListHelper
    {
        public string AmCode { get; set; } = null!;

        public string AmGendesc { get; set; } = null!;

        public string AmDetdesc { get; set; } = null!;

        public string AmLangtyp { get; set; } = null!;

        public string AmInext { get; set; } = null!;

        public string AmInloc { get; set; } = null!;

        public string AmOutmext { get; set; } = null!;

        public string AmOutmloc { get; set; } = null!;

        public string AmOutrext { get; set; } = null!;

        public string AmOutrloc { get; set; } = null!;

        public string AmCusmloc { get; set; } = null!;

        public string AmCusrloc { get; set; } = null!;

        public bool AmHoldF { get; set; }

        public int AmRecno { get; set; }

        public int AmPjrecno { get; set; }

        public DateTime AmChgdate { get; set; }

        public string AmUplogin { get; set; } = null!;

        public int AmUpsfrn { get; set; }

        public int AmCrsfrn { get; set; }

        public DateTime AmCrdate { get; set; }

        public DateTime AmUpdate { get; set; }

        public string AmCrlogin { get; set; } = null!;

        public string QuickSearch { get; set; }
    }
}
