using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class InvoiceListHelper : ListHelper
    {
        public int InRecno { get; set; }

        public string InNo { get; set; } = null!;

        public DateTime InDate { get; set; }

        public string InGendesc { get; set; } = null!;

        public string InDetdesc { get; set; } = null!;

        public string InStatus { get; set; } = null!;

        public decimal InAmount { get; set; }

        public string InInvfile { get; set; } = null!;

        public int InSrrecno { get; set; }

        public int InSfrecno { get; set; }

        public DateTime InChgdate { get; set; }

        public string InUplogin { get; set; } = null!;

        public int InUpsfrn { get; set; }

        public int InCrsfrn { get; set; }

        public DateTime InCrdate { get; set; }

        public DateTime InUpdate { get; set; }

        public string InCrlogin { get; set; } = null!;

        public string QuickSearch { get; set; }
    }
}
