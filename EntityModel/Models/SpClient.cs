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

    public string? CuTown { get; set; }

    public string? CuTowncde { get; set; }

    public string CuState { get; set; } = null!;

    public string? CuPostcde { get; set; }

    public string CuCtry { get; set; } = null!;

    public string? CuRegncde { get; set; }

    public string? CuTelno { get; set; }

    public string? CuAbvdial { get; set; }

    public string? CuFaxno { get; set; }

    public string? CuWebaddr { get; set; }

    public string? CuModemno { get; set; }

    public string? CuModemty { get; set; }

    public bool CuTmF { get; set; }

    public decimal CuTmhour { get; set; }

    public decimal CuTmday { get; set; }

    public decimal CuFmsfee { get; set; }

    public DateTime CuFmsdate { get; set; }

    public string? CuPayterm { get; set; }

    public DateTime CuRptdate { get; set; }

    public DateTime CuLupdate { get; set; }

    public DateTime CuSftdate { get; set; }

    public string? CuOpsys { get; set; }

    public string? CuOsverno { get; set; }

    public string? CuNetwork { get; set; }

    public string? CuTape { get; set; }

    public string? CuDisk { get; set; }

    public string? CuPgxm { get; set; }

    public string? CuPxverno { get; set; }

    public string? CuSupsw { get; set; }

    public string? CuDistrib { get; set; }

    public string? CuBckupro { get; set; }

    public DateTime CuBckupdt { get; set; }

    public bool CuHoldF { get; set; }

    public string CuIntcomm { get; set; } = null!;

    public string CuPsadd1 { get; set; } = null!;

    public string? CuPsadd2 { get; set; }

    public string? CuPstown { get; set; }

    public string CuPsstate { get; set; } = null!;

    public string? CuPspcode { get; set; }

    public string CuPsctry { get; set; } = null!;

    public string? CuIntpwd { get; set; }

    public string? CuIntsec { get; set; }

    public bool CuOnweb { get; set; }

    public string? CuLgofl { get; set; }

    public int CuRecno { get; set; }

    public string CuSwemail { get; set; } = null!;

    public DateTime CuChgdate { get; set; }

    public bool CuCrmflg { get; set; }

    public string? CuCrm { get; set; }

    public string? CuType { get; set; }

    public string? CuIndstry { get; set; }

    public DateTime CuCnfrmdt { get; set; }

    public string? CuVpnip { get; set; }

    public string? CuVpnuser { get; set; }

    public string? CuVpnpwrd { get; set; }

    public string? CuRdpip { get; set; }

    public string? CuRdpuser { get; set; }

    public string? CuRdppwrd { get; set; }

    public string? CuLogin { get; set; }

    public int CuUsrsfrn { get; set; }

    public int CuCurecno { get; set; }

    public bool CuTestsys { get; set; }

    public string? CuCtrxip { get; set; }

    public string? CuCtrxusr { get; set; }

    public string? CuCtrxpw { get; set; }

    public string? CuRelmthd { get; set; }

    public string CuRelnote { get; set; } = null!;

    public bool CuHtmmail { get; set; }

    public string? CuUplogin { get; set; }

    public int CuUpsfrn { get; set; }

    public DateTime CuUpdate { get; set; }

    public DateTime CuCrdate { get; set; }

    public int CuCrsfrn { get; set; }

    public string? CuCrlogin { get; set; }

    public bool CuSuphold { get; set; }

    public bool CuTmonweb { get; set; }

    public bool CuManflg { get; set; }

    public int CuAccsfrn { get; set; }

    public string? CuUser1 { get; set; }

    public string? CuUser2 { get; set; }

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
