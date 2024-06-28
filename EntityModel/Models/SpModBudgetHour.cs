using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpModBudgetHour
{
    public int MbRecno { get; set; }

    public int MbMorecno { get; set; }

    public string MbType { get; set; } = null!;

    public decimal MbHours { get; set; }

    public DateTime MbUpdate { get; set; }

    public string MbUplogin { get; set; } = null!;

    public DateTime MbCrdate { get; set; }

    public string MbCrlogin { get; set; } = null!;

    public int MbCrsfrn { get; set; }

    public int MbUpsfrn { get; set; }
}
