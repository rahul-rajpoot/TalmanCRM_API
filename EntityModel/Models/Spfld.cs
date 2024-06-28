using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spfld
{
    public int FlRecno { get; set; }

    public int FlTbrecno { get; set; }

    public string FlName { get; set; } = null!;

    public string FlGendesc { get; set; } = null!;

    public DateTime FlUpdate { get; set; }

    public string FlUplogin { get; set; } = null!;

    public DateTime FlCrdate { get; set; }

    public string FlCrlogin { get; set; } = null!;

    public int FlCrsfrn { get; set; }

    public int FlUpsfrn { get; set; }

    public virtual Sptbl FlTbrecnoNavigation { get; set; } = null!;

    public virtual ICollection<Sptstfl> Sptstfls { get; set; } = new List<Sptstfl>();
}
