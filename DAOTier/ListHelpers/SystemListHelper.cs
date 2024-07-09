using DAOTeir.ListHelpers;
using EntityModel.Models;

namespace DAOTier.ListHelpers
{
    public class SystemListHelper : ListHelper
    {
       public string SyName { get; set; } = null!;

    public decimal SySeq { get; set; }

    public string SyCode { get; set; } = null!;

    public string SyDesc { get; set; } = null!;

    public decimal SyValue1 { get; set; }

    public decimal SyValue2 { get; set; }

    public string SyText1 { get; set; } = null!;

    public string SyText2 { get; set; } = null!;

    public decimal SyValue3 { get; set; }

    public decimal SyValue4 { get; set; }

    public string SyText3 { get; set; } = null!;

    public string SyText4 { get; set; } = null!;

    public DateTime? SyChgdate { get; set; }

    public string SyChguser { get; set; } = null!;

    public int SyRecno { get; set; }

    public string SyUplogin { get; set; } = null!;

    public int SyUpsfrn { get; set; }

    public int SyCrsfrn { get; set; }

    public DateTime? SyUpdate { get; set; }

    public DateTime? SyCrdate { get; set; }

    public string SyCrlogin { get; set; } = null!;

        public string QuickSearch { get; set; }
    }
}
