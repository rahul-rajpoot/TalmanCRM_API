using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class CpiIncreementListHelper : ListHelper
    {
        public int RecNo { get; set; }

        public int? Years { get; set; }

        public decimal? CpiIncreement1 { get; set; }

        public int? ClientRecNo { get; set; }

        public DateTime? CreateDate { get; set; }

        public int? CreatedByRecno { get; set; }

        public DateTime? LastUpdateDate { get; set; }

        public int? LastUpdateBy { get; set; }
    }
}
