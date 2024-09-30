using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpSrbudgetHour
{
    public int SbRecno { get; set; }

    public int SbSrrecno { get; set; }

    public string SbType { get; set; } = null!;

    public decimal SbHours { get; set; }

    public DateTime SbUpdate { get; set; }

    public string? SbUplogin { get; set; }

    public DateTime SbCrdate { get; set; }

    public string? SbCrlogin { get; set; }

    public int SbCrsfrn { get; set; }

    public int SbUpsfrn { get; set; }

    public virtual SpSupportRequest SbSrrecnoNavigation { get; set; } = null!;
}
