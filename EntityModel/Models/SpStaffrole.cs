
using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpStaffrole
{
    public int FrRecno { get; set; }

    public int? FrSfrecno { get; set; }

    public string? FrRole { get; set; }

    public DateTime? FrUpdate { get; set; }

    public string? FrUplogin { get; set; }

    public DateTime? FrCrdate { get; set; }

    public string? FrCrlogin { get; set; }
}
