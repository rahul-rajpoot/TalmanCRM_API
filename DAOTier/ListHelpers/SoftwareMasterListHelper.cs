using DAOTeir.ListHelpers;
using EntityModel.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAOTier.ListHelpers
{
    public class SoftwareMasterListHelper : ListHelper
    {
        public string SmInname { get; set; } = null!;

        public string SmInext { get; set; } = null!;

        public string SmInloc { get; set; } = null!;

        public string SmOutmnam { get; set; } = null!;

        public string SmOutmext { get; set; } = null!;

        public string SmOutmloc { get; set; } = null!;

        public string SmOutrnam { get; set; } = null!;

        public string SmOutrext { get; set; } = null!;

        public string SmOutrloc { get; set; } = null!;

        public string SmCusmnam { get; set; } = null!;

        public string SmCusmext { get; set; } = null!;

        public string SmCusmloc { get; set; } = null!;

        public string SmCusrnam { get; set; } = null!;

        public string SmCusrext { get; set; } = null!;

        public string SmCusrloc { get; set; } = null!;

        public string SmGendesc { get; set; } = null!;

        public string SmDetdesc { get; set; } = null!;

        public string SmType { get; set; } = null!;

        public DateTime SmDateadd { get; set; }

        public string SmVersno { get; set; } = null!;

        public DateTime SmDatevup { get; set; }

        public DateTime SmDatefil { get; set; }

        public DateTime SmDatelck { get; set; }

        public DateTime SmDateul { get; set; }

        public string SmRelcmd { get; set; } = null!;

        public bool SmHoldF { get; set; }

        public bool SmSendF { get; set; }

        public string SmLinkna1 { get; set; } = null!;

        public string SmLinkex1 { get; set; } = null!;

        public string SmLinkna2 { get; set; } = null!;

        public string SmLinkex2 { get; set; } = null!;

        public string SmLinkna3 { get; set; } = null!;

        public string SmLinkex3 { get; set; } = null!;

        public string SmLinkna4 { get; set; } = null!;

        public string SmLinkex4 { get; set; } = null!;

        public string SmLinkna5 { get; set; } = null!;

        public string SmLinkex5 { get; set; } = null!;

        public decimal SmFilesz { get; set; }

        public decimal SmFilechk { get; set; }

        public DateTime SmFiledt { get; set; }

        public bool SmDefunct { get; set; }

        public int SmRecno { get; set; }

        public DateTime SmChgdate { get; set; }

        public DateTime SmUpddate { get; set; }

        public int SmAmrecno { get; set; }

        public string SmLangtyp { get; set; } = null!;

        public int SmMrrecno { get; set; }

        public int SmLcksfrn { get; set; }

        public int SmOwnsfrn { get; set; }

        public int SmModsfrn { get; set; }

        public string SmRelease { get; set; } = null!;

        public string SmUplogin { get; set; } = null!;

        public int SmUpsfrn { get; set; }

        public int SmCrsfrn { get; set; }

        public DateTime SmCrdate { get; set; }

        public DateTime SmUpdate { get; set; }

        public string SmCrlogin { get; set; } = null!;

        public bool SmVdfstat { get; set; }

        public int ReleaseNo { get; set; }

        public virtual ICollection<SpClientSoftware> SpClientSoftwares { get; set; } = new List<SpClientSoftware>();

        public virtual ICollection<SpReleaseSoftware> SpReleaseSoftwares { get; set; } = new List<SpReleaseSoftware>();

        public virtual ICollection<SpZip> SpZips { get; set; } = new List<SpZip>();

        public virtual ICollection<Sptest> Sptests { get; set; } = new List<Sptest>();
        public string QuickSearch { get; set; }
    }
}
