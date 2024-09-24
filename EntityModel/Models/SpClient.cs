using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpClient
{
    public string CuNo { get; set; } = null!;

    public bool CuObsolF { get; set; }

    public string CuName { get; set; } = null!;

    public string CuAdd1 { get; set; } = null!;

    public string CuAdd2 { get; set; } = null!;

    public string CuTown { get; set; } = null!;

    public string CuTowncde { get; set; } = null!;

    public string CuState { get; set; } = null!;

    public string CuPostcde { get; set; } = null!;

    public string CuCtry { get; set; } = null!;

    public string CuRegncde { get; set; } = null!;

    public string CuTelno { get; set; } = null!;

    public string CuAbvdial { get; set; } = null!;

    public string CuFaxno { get; set; } = null!;

    public string CuWebaddr { get; set; } = null!;

    public string CuModemno { get; set; } = null!;

    public string CuModemty { get; set; } = null!;

    public bool CuTmF { get; set; }

    public decimal CuTmhour { get; set; }

    public decimal CuTmday { get; set; }

    public decimal CuFmsfee { get; set; }

    public DateTime CuFmsdate { get; set; }

    public string CuPayterm { get; set; } = null!;

    public DateTime CuRptdate { get; set; }

    public DateTime CuLupdate { get; set; }

    public DateTime CuSftdate { get; set; }

    public string CuOpsys { get; set; } = null!;

    public string CuOsverno { get; set; } = null!;

    public string CuNetwork { get; set; } = null!;

    public string CuTape { get; set; } = null!;

    public string CuDisk { get; set; } = null!;

    public string CuPgxm { get; set; } = null!;

    public string CuPxverno { get; set; } = null!;

    public string CuSupsw { get; set; } = null!;

    public string CuDistrib { get; set; } = null!;

    public string CuBckupro { get; set; } = null!;

    public DateTime CuBckupdt { get; set; }

    public bool CuHoldF { get; set; }

    public string CuIntcomm { get; set; } = null!;

    public string CuPsadd1 { get; set; } = null!;

    public string CuPsadd2 { get; set; } = null!;

    public string CuPstown { get; set; } = null!;

    public string CuPsstate { get; set; } = null!;
    
    public string CuPspcode { get; set; } = null!;

    public string CuPsctry { get; set; } = null!;

    public string CuIntpwd { get; set; } = null!;

    public string CuIntsec { get; set; } = null!;

    public bool CuOnweb { get; set; }

    public string CuLgofl { get; set; } = null!;

    public int CuRecno { get; set; }

    public string CuSwemail { get; set; } = null!;

    public DateTime CuChgdate { get; set; }

    public bool CuCrmflg { get; set; }

    public string CuCrm { get; set; } = null!;

    public string CuType { get; set; } = null!;

    public string CuIndstry { get; set; } = null!;

    public DateTime CuCnfrmdt { get; set; }

    public string CuVpnip { get; set; } = null!;

    public string CuVpnuser { get; set; } = null!;

    public string CuVpnpwrd { get; set; } = null!;

    public string CuRdpip { get; set; } = null!;

    public string CuRdpuser { get; set; } = null!;

    public string CuRdppwrd { get; set; } = null!;

    public string CuLogin { get; set; } = null!;

    public int CuUsrsfrn { get; set; }

    public int CuCurecno { get; set; }

    public bool CuTestsys { get; set; }

    public string CuCtrxip { get; set; } = null!;

    public string CuCtrxusr { get; set; } = null!;

    public string CuCtrxpw { get; set; } = null!;

    public string CuRelmthd { get; set; } = null!;

    public string CuRelnote { get; set; } = null!;

    public bool CuHtmmail { get; set; }

    public string CuUplogin { get; set; } = null!;

    public int CuUpsfrn { get; set; }

    public DateTime CuUpdate { get; set; }

    public DateTime CuCrdate { get; set; }

    public int CuCrsfrn { get; set; }

    public string CuCrlogin { get; set; } = null!;

    public bool CuSuphold { get; set; }

    public bool CuTmonweb { get; set; }

    public bool CuManflg { get; set; }

    public int CuAccsfrn { get; set; }

    public string CuUser1 { get; set; } = null!;

    public string CuUser2 { get; set; } = null!;

    public string? ReleaseInstallBy { get; set; }

    public bool? OverrideCpiIncr { get; set; }

    public decimal? CpiIncrement { get; set; }

    public decimal? CreditAmount { get; set; }

    public decimal? TotalDueAmount { get; set; }

    public decimal? SlaHrUsed { get; set; }

    public decimal? TotalSlaHr { get; set; }

    public DateTime? SlaFromDate { get; set; }

    public DateTime? SlaToDate { get; set; }

    public virtual ICollection<SpClientSoftware> SpClientSoftwares { get; set; } = new List<SpClientSoftware>();

    public virtual ICollection<Spodet> Spodets { get; set; } = new List<Spodet>();

    public virtual ICollection<Spusrt> Spusrts { get; set; } = new List<Spusrt>();
}
