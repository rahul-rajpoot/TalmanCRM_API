using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpZip
{
    public int ZpRecno { get; set; }

    public string ZpGendesc { get; set; } = null!;

    public string ZpFile { get; set; } = null!;

    public int ZpSmrecno { get; set; }

    public DateTime ZpUpdate { get; set; }

    public DateTime ZpCrdate { get; set; }

    public int ZpCrsfrn { get; set; }

    public string ZpUplogin { get; set; } = null!;

    public int ZpUpsfrn { get; set; }

    public string ZpCrlogin { get; set; } = null!;

    public virtual SpSoftwareMaster ZpSmrecnoNavigation { get; set; } = null!;
}
