using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spmemo
{
    public string MeCode { get; set; } = null!;

    public string MeName { get; set; } = null!;

    public string MeBody { get; set; } = null!;

    public int MeRecno { get; set; }

    public string MeUplogin { get; set; } = null!;

    public int MeUpsfrn { get; set; }

    public int MeCrsfrn { get; set; }

    public DateTime MeCrdate { get; set; }

    public DateTime MeUpdate { get; set; }

    public string MeCrlogin { get; set; } = null!;
}
