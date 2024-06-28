using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpPublicHoliday
{
    public int PhRecno { get; set; }

    public DateTime PhDate { get; set; }

    public string PhDesc { get; set; } = null!;

    public int PhUpsfrn { get; set; }

    public string PhUplogin { get; set; } = null!;

    public int PhCrsfrn { get; set; }

    public DateTime PhUpdate { get; set; }

    public DateTime PhCrdate { get; set; }

    public string PhCrlogin { get; set; } = null!;
}
