using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpContactFlag
{
    public int CfRecno { get; set; }

    public int CfCtrecno { get; set; }

    public string CfFlag { get; set; } = null!;

    public DateTime CfUpdate { get; set; }

    public string CfUplogin { get; set; } = null!;

    public DateTime CfCrdate { get; set; }

    public string CfCrlogin { get; set; } = null!;
}
