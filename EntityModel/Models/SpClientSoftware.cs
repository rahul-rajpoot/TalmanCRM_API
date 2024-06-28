using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpClientSoftware
{
    public string CwCusfnam { get; set; } = null!;

    public string CwCusfext { get; set; } = null!;

    public string CwCusfloc { get; set; } = null!;

    public string CwVerssnd { get; set; } = null!;

    public DateTime CwDatesnd { get; set; }

    public string CwVersprv { get; set; } = null!;

    public DateTime CwDateprv { get; set; }

    public string CwVersins { get; set; } = null!;

    public DateTime CwDateins { get; set; }

    public string CwInscmd { get; set; } = null!;

    public bool CwHoldF { get; set; }

    public int CwRecno { get; set; }

    public DateTime CwChgdate { get; set; }

    public int CwCurecno { get; set; }

    public int CwSmrecno { get; set; }

    public decimal CwLoads { get; set; }

    public decimal CwExits { get; set; }

    public DateTime CwFrstrun { get; set; }

    public DateTime CwLastrun { get; set; }

    public DateTime CwInstrun { get; set; }

    public string CwUplogin { get; set; } = null!;

    public int CwUpsfrn { get; set; }

    public int CwCrsfrn { get; set; }

    public DateTime CwCrdate { get; set; }

    public DateTime CwUpdate { get; set; }

    public string CwCrlogin { get; set; } = null!;

    public virtual SpClient CwCurecnoNavigation { get; set; } = null!;

    public virtual SpSoftwareMaster CwSmrecnoNavigation { get; set; } = null!;
}
