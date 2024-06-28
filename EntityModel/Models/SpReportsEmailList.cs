using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpReportsEmailList
{
    public int ReRecno { get; set; }

    public int ReCtrecno { get; set; }

    public string ReReport { get; set; } = null!;

    public DateTime ReUpdate { get; set; }

    public string ReUplogin { get; set; } = null!;

    public DateTime ReCrdate { get; set; }

    public string ReCrlogin { get; set; } = null!;

    public virtual SpContact ReCtrecnoNavigation { get; set; } = null!;
}
