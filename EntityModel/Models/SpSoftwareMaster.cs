using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpSoftwareMaster
{
    public string SmInname { get; set; } = null!;

    public string? SmInext { get; set; }

    public string SmInloc { get; set; } = null!;

    public string? SmOutmnam { get; set; }

    public string? SmOutmext { get; set; }

    public string SmOutmloc { get; set; } = null!;

    public string? SmOutrnam { get; set; }

    public string? SmOutrext { get; set; }

    public string? SmOutrloc { get; set; }

    public string? SmCusmnam { get; set; }

    public string? SmCusmext { get; set; }

    public string SmCusmloc { get; set; } = null!;

    public string? SmCusrnam { get; set; }

    public string? SmCusrext { get; set; }

    public string? SmCusrloc { get; set; }

    public string? SmGendesc { get; set; }

    public string SmDetdesc { get; set; } = null!;

    public string? SmType { get; set; }

    public DateTime SmDateadd { get; set; }

    public string? SmVersno { get; set; }

    public DateTime SmDatevup { get; set; }

    public DateTime SmDatefil { get; set; }

    public DateTime SmDatelck { get; set; }

    public DateTime SmDateul { get; set; }

    public string SmRelcmd { get; set; } = null!;

    public bool SmHoldF { get; set; }

    public bool SmSendF { get; set; }

    public string? SmLinkna1 { get; set; }

    public string? SmLinkex1 { get; set; }

    public string? SmLinkna2 { get; set; }

    public string? SmLinkex2 { get; set; }

    public string? SmLinkna3 { get; set; }

    public string? SmLinkex3 { get; set; }

    public string? SmLinkna4 { get; set; }

    public string? SmLinkex4 { get; set; }

    public string? SmLinkna5 { get; set; }

    public string? SmLinkex5 { get; set; }

    public decimal SmFilesz { get; set; }

    public decimal SmFilechk { get; set; }

    public DateTime SmFiledt { get; set; }

    public bool SmDefunct { get; set; }

    public int SmRecno { get; set; }

    public DateTime SmChgdate { get; set; }

    public DateTime SmUpddate { get; set; }

    public int SmAmrecno { get; set; }

    public string? SmLangtyp { get; set; }

    public int SmMrrecno { get; set; }

    public int SmLcksfrn { get; set; }

    public int SmOwnsfrn { get; set; }

    public int SmModsfrn { get; set; }

    public string? SmRelease { get; set; }

    public string? SmUplogin { get; set; }

    public int SmUpsfrn { get; set; }

    public int SmCrsfrn { get; set; }

    public DateTime SmCrdate { get; set; }

    public DateTime SmUpdate { get; set; }

    public string? SmCrlogin { get; set; }

    public bool SmVdfstat { get; set; }

    public int? Status { get; set; }

    public virtual ICollection<SpClientSoftware> SpClientSoftwares { get; set; } = new List<SpClientSoftware>();

    public virtual ICollection<SpZip> SpZips { get; set; } = new List<SpZip>();

    public virtual ICollection<Sptest> Sptests { get; set; } = new List<Sptest>();
}
