using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spdpnd
{
    public int DpRecno { get; set; }

    public int DpSmrecpr { get; set; }

    public int DpSmrecch { get; set; }

    public string DpVersno { get; set; } = null!;

    public string DpChfile { get; set; } = null!;

    public DateTime DpChgdate { get; set; }

    public string DpUplogin { get; set; } = null!;

    public int DpUpsfrn { get; set; }

    public DateTime DpCrdate { get; set; }

    public DateTime DpUpdate { get; set; }

    public int DpCrsfrn { get; set; }

    public string DpCrlogin { get; set; } = null!;
}
