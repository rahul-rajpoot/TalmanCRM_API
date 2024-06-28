using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Sptstlog
{
    public int TlRecno { get; set; }

    public int TlDlrecno { get; set; }

    public int TlMorecno { get; set; }

    public string TlPrgnotes { get; set; } = null!;

    public string TlTstrslt { get; set; } = null!;

    public DateTime TlUpdate { get; set; }

    public string TlUplogin { get; set; } = null!;

    public DateTime TlCrdate { get; set; }

    public string TlCrlogin { get; set; } = null!;

    public int TlCrsfrn { get; set; }

    public int TlUpsfrn { get; set; }

    public virtual ICollection<Sptsterr> Sptsterrs { get; set; } = new List<Sptsterr>();

    public virtual Spdflog TlDlrecnoNavigation { get; set; } = null!;

    public virtual SpModification TlMorecnoNavigation { get; set; } = null!;
}
