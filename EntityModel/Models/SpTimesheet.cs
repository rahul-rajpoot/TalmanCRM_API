using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpTimesheet
{
    public int TsRecno { get; set; }

    public int TsSfrecno { get; set; }

    public int TsMorecno { get; set; }

    public int TsSrrecno { get; set; }

    public string TsCategry { get; set; } = null!;

    public DateTime TsSttime { get; set; }

    public decimal TsMinutes { get; set; }

    public bool TsChgeF { get; set; }

    public bool TsComplet { get; set; }

    public string TsNotes { get; set; } = null!;

    public DateTime TsChgdate { get; set; }

    public int TsInrecno { get; set; }

    public string TsItemid { get; set; } = null!;

    public string TsUplogin { get; set; } = null!;

    public int TsUpsfrn { get; set; }

    public int TsCrsfrn { get; set; }

    public DateTime TsUpdate { get; set; }

    public DateTime TsCrdate { get; set; }

    public string TsCrlogin { get; set; } = null!;

    public string TsGendesc { get; set; } = null!;

    public string? TsSource { get; set; }

    public string? CommDirection { get; set; }

    public int? TsCuCtrecno { get; set; }

    public bool TsInternalOnly { get; set; }

    public string? ToEmail { get; set; }

    public string? CcEmail { get; set; }

    public string? ChangeStatusSrTo { get; set; }

    public virtual ICollection<Sphol> Sphols { get; set; } = new List<Sphol>();
}
