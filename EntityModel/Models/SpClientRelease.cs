using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpClientRelease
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

    public bool? IsSend { get; set; }

    public DateTime? SendDate { get; set; }

    public int? LiveBy { get; set; }

    public int? SendBy { get; set; }

    public bool? IsApplied { get; set; }
}
