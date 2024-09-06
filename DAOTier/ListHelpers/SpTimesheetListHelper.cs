using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class SpTimesheetListHelper : ListHelper
    {
        public int TsRecno { get; set; }

        public int TsSfrecno { get; set; }

        public int TsMorecno { get; set; }

        public int TsSrrecno { get; set; }

        public string? TsCategry { get; set; }

        public DateTime? TsSttime { get; set; }

        public decimal TsMinutes { get; set; }

        public bool? TsChgeF { get; set; }

        public bool TsComplet { get; set; }

        public string? TsNotes { get; set; }

        public DateTime? TsChgdate { get; set; }

        public int TsInrecno { get; set; }

        public string? TsItemid { get; set; }

        public string? TsUplogin { get; set; }

        public int TsUpsfrn { get; set; }

        public int TsCrsfrn { get; set; }

        public DateTime TsUpdate { get; set; }

        public DateTime TsCrdate { get; set; }

        public string? TsCrlogin { get; set; }

        public string? TsGendesc { get; set; }

        public string QuickSearch { get; set; }

        public int? CuRecno { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        //public int? StaffData { get; set; } // This could be a string, or a list depending on how you process it
        public List<int> StaffData { get; set; } // or int[] StaffData depending on your needs
        public string? SrWithFilter { get; set; }

    }
}
