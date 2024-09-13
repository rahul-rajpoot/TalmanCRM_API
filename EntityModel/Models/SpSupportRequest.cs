using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpSupportRequest
{
    public string SrNo { get; set; } = null!;

    public string SrContact { get; set; } = null!;

    public DateTime SrIndate { get; set; }

    public DateTime SrReqdate { get; set; }

    public DateTime SrOutdate { get; set; }

    public DateTime SrDateupd { get; set; }

    public string SrTimeupd { get; set; } = null!;

    public string SrGendesc { get; set; } = null!;

    public string SrDetdesc { get; set; } = null!;

    public string SrIntcomm { get; set; } = null!;

    public string SrPrty { get; set; } = null!;

    public string SrStat { get; set; } = null!;

    public string SrCatg { get; set; } = null!;

    public bool SrTmF { get; set; }

    public string SrQuostat { get; set; } = null!;

    public string SrQuotno { get; set; } = null!;

    public string SrInvno { get; set; } = null!;

    public DateTime SrInvdate { get; set; }

    public string SrCosttyp { get; set; } = null!;

    public decimal SrCostamt { get; set; }

    public decimal SrChance { get; set; }

    public decimal SrBudhour { get; set; }

    public string SrPayterm { get; set; } = null!;

    public decimal SrDepamt { get; set; }

    public string SrDepinv { get; set; } = null!;

    public DateTime SrDepdate { get; set; }

    public string SrBugfix { get; set; } = null!;

    public int SrRecno { get; set; }

    public DateTime SrChgdate { get; set; }

    public bool SrMangflg { get; set; }

    public int SrCurecno { get; set; }

    public int SrPjrecno { get; set; }

    public int SrLogsfrn { get; set; }

    public int SrAsgsfrn { get; set; }

    public string SrInstat { get; set; } = null!;

    public bool SrLogupd { get; set; }

    public bool SrAsgupd { get; set; }

    public DateTime SrUpdate { get; set; }

    public string SrUplogin { get; set; } = null!;

    public int SrUpsfrn { get; set; }

    public string SrCrlogin { get; set; } = null!;

    public int SrCrsfrn { get; set; }

    public DateTime SrCrdate { get; set; }

    public DateTime SrEdelvd { get; set; }

    public DateTime SrNactd { get; set; }

    public int SrExcrate { get; set; }

    public int SrSeq { get; set; }

    public int SrSgrecno { get; set; }

    public int? SrType { get; set; }

    public string? SrDescription { get; set; }

    public string? SrSource { get; set; }

    public bool? ModAwaitingStatusFlag { get; set; }

    public virtual ICollection<SpSrbudgetHour> SpSrbudgetHours { get; set; } = new List<SpSrbudgetHour>();

    public virtual ICollection<SpSrstatusHistory> SpSrstatusHistories { get; set; } = new List<SpSrstatusHistory>();
}
