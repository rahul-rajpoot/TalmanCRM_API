using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpClientVisit
{
    public int VsRecno { get; set; }

    public int VsSfrecno { get; set; }

    public int VsCurecno { get; set; }

    public DateTime VsDate { get; set; }

    public string VsNotes { get; set; } = null!;

    public DateTime VsUpdate { get; set; }

    public DateTime VsCrdate { get; set; }

    public DateTime VsChgdate { get; set; }

    public int VsCrsfrn { get; set; }

    public string VsUplogin { get; set; } = null!;

    public int VsUpsfrn { get; set; }

    public string VsCrlogin { get; set; } = null!;

    public virtual SpClient VsCurecnoNavigation { get; set; } = null!;

    public virtual SpStaff VsSfrecnoNavigation { get; set; } = null!;
}
