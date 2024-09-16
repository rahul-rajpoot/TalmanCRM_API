using DAOTeir.ListHelpers;

namespace DAOTier.ListHelpers
{
    public class ProjectListHelper : ListHelper
    {
        public string PjNo { get; set; } = null!;

        public bool PjRdF { get; set; }

        public string PjName { get; set; } = null!;

        public string PjDesc { get; set; } = null!;

        public DateTime PjFrdate { get; set; }

        public DateTime PjTodate { get; set; }

        public int PjRecno { get; set; }

        public DateTime PjChgdate { get; set; }

        public string PjUplogin { get; set; } = null!;

        public int PjUpsfrn { get; set; }

        public int PjCrsfrn { get; set; }

        public DateTime PjCrdate { get; set; }

        public DateTime PjUpdate { get; set; }

        public string PjStatus { get; set; } = null!;

        public bool PjDefault { get; set; }

        public string PjCrlogin { get; set; } = null!;
        public string? startInDate { get; set; }

        public string? endInDate { get; set; }
        public string QuickSearch { get; set; } = null!;
        }
}
