using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spnum
{
    public int NuRecno { get; set; }

    public DateTime NuUpdate { get; set; }

    public string NuUplogin { get; set; } = null!;

    public int NuUpsfrn { get; set; }

    public int NuCrsfrn { get; set; }

    public DateTime NuCrdate { get; set; }

    public string NuCrlogin { get; set; } = null!;
}
