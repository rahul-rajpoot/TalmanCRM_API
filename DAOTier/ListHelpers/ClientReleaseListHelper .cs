using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class ClientReleaseListHelper : ListHelper
    {
        public int CrRecno { get; set; }

        public int CrCurecno { get; set; }

        public int CrMrrecno { get; set; }

        public DateTime CrEtdate { get; set; }

        public DateTime CrEldate { get; set; }

        public DateTime CrAtdate { get; set; }

        public DateTime CrAldate { get; set; }

        public string CrGendesc { get; set; } = null!;

        public string CrNotes { get; set; } = null!;

        public int CrSfrecno { get; set; }

        public int CrUsrsfrn { get; set; }

        public string CrLogin { get; set; } = null!;

        public DateTime CrChgdate { get; set; }

        public string CrUplogin { get; set; } = null!;

        public int CrUpsfrn { get; set; }

        public int CrCrsfrn { get; set; }

        public DateTime CrUpdate { get; set; }

        public DateTime CrCrdate { get; set; }

        public string CrCrlogin { get; set; } = null!;

        public virtual SpMajorRelease CrMrrecnoNavigation { get; set; } = null!;

        public string QuickSearch { get; set; }
    }

    
    }

