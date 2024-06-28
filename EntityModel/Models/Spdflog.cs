using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spdflog
{
    public int DlRecno { get; set; }

    public int DlTdrecno { get; set; }

    public string DlSdir { get; set; } = null!;

    public string DlSfile { get; set; } = null!;

    public string DlNotes { get; set; } = null!;

    public DateTime DlUpdate { get; set; }

    public string DlUplogin { get; set; } = null!;

    public DateTime DlCrdate { get; set; }

    public string DlCrlogin { get; set; } = null!;

    public int DlCrsfrn { get; set; }

    public int DlUpsfrn { get; set; }

    public virtual Sptstdf DlTdrecnoNavigation { get; set; } = null!;

    public virtual ICollection<Sptstlog> Sptstlogs { get; set; } = new List<Sptstlog>();
}
