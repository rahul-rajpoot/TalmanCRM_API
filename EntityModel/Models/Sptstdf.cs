using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Sptstdf
{
    public int TdRecno { get; set; }

    public int TdTtrecno { get; set; }

    public string TdName { get; set; } = null!;

    public string TdTfile { get; set; } = null!;

    public string TdSfile { get; set; } = null!;

    public string TdNotes { get; set; } = null!;

    public string TdSdir { get; set; } = null!;

    public string TdTdir { get; set; } = null!;

    public string TdSddir { get; set; } = null!;

    public string TdTddir { get; set; } = null!;

    public DateTime TdUpdate { get; set; }

    public string TdUplogin { get; set; } = null!;

    public DateTime TdCrdate { get; set; }

    public string TdCrlogin { get; set; } = null!;

    public int TdCrsfrn { get; set; }

    public int TdUpsfrn { get; set; }

    public virtual ICollection<Spdflog> Spdflogs { get; set; } = new List<Spdflog>();

    public virtual Sptest TdTtrecnoNavigation { get; set; } = null!;
}
