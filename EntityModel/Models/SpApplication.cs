using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpApplication
{
    public string AmCode { get; set; } = null!;

    public string AmGendesc { get; set; } = null!;

    public string AmDetdesc { get; set; } = null!;

    public string? AmLangtyp { get; set; }

    public string? AmInext { get; set; }

    public string? AmInloc { get; set; }

    public string? AmOutmext { get; set; }

    public string? AmOutmloc { get; set; }

    public string? AmOutrext { get; set; }

    public string? AmOutrloc { get; set; }

    public string? AmCusmloc { get; set; }

    public string? AmCusrloc { get; set; }

    public bool AmHoldF { get; set; }

    public int AmRecno { get; set; }

    public int AmPjrecno { get; set; }

    public DateTime AmChgdate { get; set; }

    public string? AmUplogin { get; set; }

    public int AmUpsfrn { get; set; }

    public int AmCrsfrn { get; set; }

    public DateTime AmCrdate { get; set; }

    public DateTime AmUpdate { get; set; }

    public string? AmCrlogin { get; set; }

    public int? Status { get; set; }

    public int? ChangeStatusBy { get; set; }

    public DateTime? ChangeStatusDate { get; set; }
}
