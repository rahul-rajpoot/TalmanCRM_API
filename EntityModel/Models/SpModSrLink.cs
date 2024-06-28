using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpModSrLink
{
    public string MsMono { get; set; } = null!;

    public string MsSrno { get; set; } = null!;

    public DateTime MsChgdate { get; set; }

    public int MsRecno { get; set; }

    public string MsUplogin { get; set; } = null!;

    public int MsUpsfrn { get; set; }

    public DateTime MsUpdate { get; set; }

    public int MsCrsfrn { get; set; }

    public DateTime MsCrdate { get; set; }

    public string MsCrlogin { get; set; } = null!;
}
