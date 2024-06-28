using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spsecr
{
    public string ScType { get; set; } = null!;

    public string ScDocode { get; set; } = null!;

    public string ScOrgroup { get; set; } = null!;

    public string ScPrname { get; set; } = null!;

    public string ScVrname { get; set; } = null!;

    public string ScPbname { get; set; } = null!;

    public string ScSlevel { get; set; } = null!;

    public string ScPasswd { get; set; } = null!;

    public int ScRecno { get; set; }

    public int ScCrsfrn { get; set; }

    public string ScUplogin { get; set; } = null!;

    public int ScUpsfrn { get; set; }

    public DateTime ScUpdate { get; set; }

    public DateTime ScCrdate { get; set; }

    public string ScCrlogin { get; set; } = null!;
}
