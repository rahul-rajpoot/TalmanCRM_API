using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Sptbl
{
    public int TbRecno { get; set; }

    public string TbName { get; set; } = null!;

    public string TbGendesc { get; set; } = null!;

    public DateTime TbUpdate { get; set; }

    public string TbUplogin { get; set; } = null!;

    public DateTime TbCrdate { get; set; }

    public string TbCrlogin { get; set; } = null!;

    public int TbCrsfrn { get; set; }

    public int TbUpsfrn { get; set; }

    public virtual ICollection<Spfld> Spflds { get; set; } = new List<Spfld>();
}
