using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Sptsterr
{
    public int TeRecno { get; set; }

    public int TeTlrecno { get; set; }

    public string? TeFile { get; set; }

    public string? TeField { get; set; }

    public string? TeError { get; set; }

    public string? TeTarget { get; set; }

    public string? TeSource { get; set; }

    public DateTime TeUpdate { get; set; }

    public string TeUplogin { get; set; } = null!;

    public DateTime TeCrdate { get; set; }

    public string TeCrlogin { get; set; } = null!;

    public int TeCrsfrn { get; set; }

    public int TeUpsfrn { get; set; }

    public virtual Sptstlog TeTlrecnoNavigation { get; set; } = null!;
}
