using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Sptest
{
    public int TtRecno { get; set; }

    public int TtSmrecno { get; set; }

    public string TtName { get; set; } = null!;

    public string TtGendesc { get; set; } = null!;

    public string TtNotes { get; set; } = null!;

    public DateTime TtUpdate { get; set; }

    public string TtUplogin { get; set; } = null!;

    public DateTime TtCrdate { get; set; }

    public string TtCrlogin { get; set; } = null!;

    public int TtCrsfrn { get; set; }

    public int TtUpsfrn { get; set; }

    public virtual ICollection<Sptstdf> Sptstdfs { get; set; } = new List<Sptstdf>();

    public virtual ICollection<Sptstfl> Sptstfls { get; set; } = new List<Sptstfl>();

    public virtual SpSoftwareMaster TtSmrecnoNavigation { get; set; } = null!;
}
