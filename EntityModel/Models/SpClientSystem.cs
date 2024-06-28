using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpClientSystem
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

    public virtual SpClient CsCurecnoNavigation { get; set; } = null!;
}
