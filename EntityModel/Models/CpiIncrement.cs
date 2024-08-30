using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class CpiIncrement
{
    public int RecNo { get; set; }

    public int? Years { get; set; }

    public decimal? CpiIncrement1 { get; set; }

    public int? ClientRecNo { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? CreatedByRecno { get; set; }

    public DateTime? LastUpdateDate { get; set; }

    public int? LastUpdateBy { get; set; }

    public string? Status { get; set; }
}
