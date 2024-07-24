using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpStaff
{
    public string SfNo { get; set; } = null!;

    public string SfName { get; set; } = null!;

    public string SfDept { get; set; } = null!;

    public decimal SfCost { get; set; }

    public decimal SfRdcost { get; set; }

    public string SfDefdir { get; set; } = null!;

    public int SfRecno { get; set; }

    public DateTime SfStdate { get; set; }

    public DateTime SfEndate { get; set; }

    public DateTime SfBrthday { get; set; }

    public string SfPhone { get; set; } = null!;

    public string SfMobile { get; set; } = null!;

    public string SfEmail { get; set; } = null!;

    public DateTime SfChgdate { get; set; }

    public DateTime SfCrdate { get; set; }

    public string SfTccrole { get; set; } = null!;

    public bool SfSndalrt { get; set; }

    public bool SfRcvalrt { get; set; }

    public bool SfLogts { get; set; }

    public string SfSwdir { get; set; } = null!;

    public string SfTelext { get; set; } = null!;

    public int SfSfrecno { get; set; }

    public DateTime SfUpdate { get; set; }

    public int SfUpsfrn { get; set; }

    public string SfUplogin { get; set; } = null!;

    public int SfCrsfrn { get; set; }

    public string SfCrlogin { get; set; } = null!;

    public string SfIp { get; set; } = null!;

    public string? Password { get; set; }

    public string? AuthToken { get; set; }

    public int Status { get; set; }

    public virtual ICollection<SpClientVisit> SpClientVisits { get; set; } = new List<SpClientVisit>();

    public virtual ICollection<SpControl> SpControls { get; set; } = new List<SpControl>();

    public virtual ICollection<Sphol> Sphols { get; set; } = new List<Sphol>();

    public virtual ICollection<Spodet> Spodets { get; set; } = new List<Spodet>();
}
