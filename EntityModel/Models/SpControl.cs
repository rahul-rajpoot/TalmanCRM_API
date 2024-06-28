using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpControl
{
    public decimal CnLastinv { get; set; }

    public decimal CnLastsrq { get; set; }

    public decimal CnLastmod { get; set; }

    public string CnName { get; set; } = null!;

    public string CnAdd1 { get; set; } = null!;

    public string CnAdd2 { get; set; } = null!;

    public string CnAdd3 { get; set; } = null!;

    public string CnAdd4 { get; set; } = null!;

    public string CnAdd5 { get; set; } = null!;

    public decimal CnAdmrate { get; set; }

    public decimal CnAnlrate { get; set; }

    public decimal CnPrgrate { get; set; }

    public decimal CnMorecno { get; set; }

    public decimal CnSrrecno { get; set; }

    public decimal CnCwrecno { get; set; }

    public decimal CnSmrecno { get; set; }

    public decimal CnCtrecno { get; set; }

    public int CnCurecno { get; set; }

    public decimal CnAmrecno { get; set; }

    public decimal CnCsrecno { get; set; }

    public int CnMrrecno { get; set; }

    public int CnUtrecno { get; set; }

    public int CnSfrecno { get; set; }

    public int CnRsrecno { get; set; }

    public string CnPdmloc { get; set; } = null!;

    public int CnRecno { get; set; }

    public int CnCrsfrn { get; set; }

    public string CnUplogin { get; set; } = null!;

    public int CnUpsfrn { get; set; }

    public DateTime CnCrdate { get; set; }

    public DateTime CmUpdate { get; set; }

    public string CnCrlogin { get; set; } = null!;

    public int CnTmrate { get; set; }

    public int CnSlarate { get; set; }

    public decimal CnGstrate { get; set; }

    public virtual SpMajorRelease CnMrrecnoNavigation { get; set; } = null!;

    public virtual SpStaff CnSfrecnoNavigation { get; set; } = null!;
}
