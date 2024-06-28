using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spord
{
    public int OrRecno { get; set; }

    public DateTime OrDate { get; set; }

    public int OrSurecno { get; set; }

    public string OrGendesc { get; set; } = null!;

    public string OrDetdesc { get; set; } = null!;

    public decimal OrDeliv { get; set; }

    public int OrUpsfrn { get; set; }

    public string OrUplogin { get; set; } = null!;

    public int OrCrsfrn { get; set; }

    public string OrCrlogin { get; set; } = null!;

    public DateTime OrUpdate { get; set; }

    public DateTime OrCrdate { get; set; }

    public virtual Spsupp OrSurecnoNavigation { get; set; } = null!;

    public virtual ICollection<Spodet> Spodets { get; set; } = new List<Spodet>();
}
