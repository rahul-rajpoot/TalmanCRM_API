using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpSrstatusHistory
{
    public int SsRecno { get; set; }

    public int SsSrrecno { get; set; }

    public string SsOldstat { get; set; } = null!;

    public string SsNewstat { get; set; } = null!;

    public DateTime SsCrdate { get; set; }

    public DateTime SsUpdate { get; set; }

    public string SsUplogin { get; set; } = null!;

    public string SsCrlogin { get; set; } = null!;

    public virtual SpSupportRequest SsSrrecnoNavigation { get; set; } = null!;
}
