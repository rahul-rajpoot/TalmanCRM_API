using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpMajorRelease
{
    public int MrRecno { get; set; }

    public string MrRelno { get; set; } = null!;

    public DateTime MrReldate { get; set; }

    public string MrType { get; set; } = null!;

    public string MrGendesc { get; set; } = null!;

    public string MrNotes { get; set; } = null!;

    public DateTime MrActdate { get; set; }

    public string MrFile { get; set; } = null!;

    public string MrRelnote { get; set; } = null!;

    public DateTime MrChgdate { get; set; }

    public string MrUplogin { get; set; } = null!;

    public int MrUpsfrn { get; set; }

    public DateTime MrUpdate { get; set; }

    public int MrCrsfrn { get; set; }

    public DateTime MrCrdate { get; set; }

    public string MrCrlogin { get; set; } = null!;

    public virtual ICollection<SpClientRelease> SpClientReleases { get; set; } = new List<SpClientRelease>();

    public virtual ICollection<SpControl> SpControls { get; set; } = new List<SpControl>();

    public virtual ICollection<SpReleaseSoftware> SpReleaseSoftwares { get; set; } = new List<SpReleaseSoftware>();
}
