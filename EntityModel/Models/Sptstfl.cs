using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Sptstfl
{
    public int TfRecno { get; set; }

    public int TfTtrecno { get; set; }

    public int TfFlrecno { get; set; }

    public bool TfIssame { get; set; }

    public bool TfIsblank { get; set; }

    public bool TfIsnow { get; set; }

    public bool TfIsexact { get; set; }

    public string TfExpres { get; set; } = null!;

    public string TfValue { get; set; } = null!;

    public DateTime TfUpdate { get; set; }

    public string TfUplogin { get; set; } = null!;

    public DateTime TfCrdate { get; set; }

    public string TfCrlogin { get; set; } = null!;

    public int TfCrsfrn { get; set; }

    public int TfUpsfrn { get; set; }

    public virtual Spfld TfFlrecnoNavigation { get; set; } = null!;

    public virtual Sptest TfTtrecnoNavigation { get; set; } = null!;
}
