using DAOTeir.ListHelpers;
using EntityModel.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAOTier.ListHelpers
{
    public class SystemCodeListHelper : ListHelper
    {
        public string CsSystem { get; set; } = null!;

        public string CsDesc { get; set; } = null!;

        public string CsSystype { get; set; } = null!;

        public int CsRecno { get; set; }

        public int CsCurecno { get; set; }

        public int CsAmrecno { get; set; }

        public DateTime CsChgdate { get; set; }

        public string CsUplogin { get; set; } = null!;

        public int CsUpsfrn { get; set; }

        public DateTime CsUpdate { get; set; }

        public int CsCrsfrn { get; set; }

        public DateTime CsCrdate { get; set; }

        public string CsCrlogin { get; set; } = null!;

        public string CsCuName { get; set; }
   
        public string CsCuCode { get; set; }

        public string CsAmCode { get; set; }

        public virtual SpClient CsCurecnoNavigation { get; set; } = null!;
        public string QuickSearch { get; set; }
    }
}
