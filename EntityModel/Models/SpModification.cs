using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpModification
{
    public string MoNo { get; set; } = null!;

    public int MoSeq { get; set; }

    public DateTime MoDatein { get; set; }

    public DateTime MoDatereq { get; set; }

    public string MoGendesc { get; set; } = null!;

    public string MoDetdesc { get; set; } = null!;

    public string MoDegdiff { get; set; } = null!;

    public string MoCategry { get; set; } = null!;

    public string MoPriorty { get; set; } = null!;

    public string MoStatus { get; set; } = null!;

    public DateTime MoDatecom { get; set; }

    public string MoVerscom { get; set; } = null!;

    public string MoRelinfo { get; set; } = null!;

    public decimal MoBanalhr { get; set; }

    public decimal MoBprgmhr { get; set; }

    public decimal MoBdochr { get; set; }

    public decimal MoBsuphr { get; set; }

    public decimal MoOanalhr { get; set; }

    public decimal MoOprgmhr { get; set; }

    public decimal MoOdochr { get; set; }

    public decimal MoOsuphr { get; set; }

    public DateTime MoSchdt { get; set; }

    public DateTime MoAppdt { get; set; }

    public DateTime MoAssdt { get; set; }

    public DateTime MoTstdt { get; set; }

    public DateTime MoQadt { get; set; }

    public string MoBugfix { get; set; } = null!;

    public int MoRecno { get; set; }

    public string MoTstnot { get; set; } = null!;

    public DateTime MoChgdate { get; set; }

    public DateTime MoCutstdt { get; set; }

    public DateTime MoTstokdt { get; set; }

    public int MoSmrecno { get; set; }

    public string MoPrgnote { get; set; } = null!;

    public DateTime MoAvadate { get; set; }

    public string MoVerstst { get; set; } = null!;

    public int MoTmrrec { get; set; }

    public int MoMrrecno { get; set; }

    public int MoLogsfrn { get; set; }

    public int MoAsgsfrn { get; set; }

    public int MoAppsfrn { get; set; }

    public int MoSchsfrn { get; set; }

    public int MoTstsfrn { get; set; }

    public int MoQasfrn { get; set; }

    public int MoComsfrn { get; set; }

    public int MoCutst { get; set; }

    public int MoCutstsf { get; set; }

    public string MoUplogin { get; set; } = null!;

    public int MoUpsfrn { get; set; }

    public int MoCrsfrn { get; set; }

    public DateTime MoCrdate { get; set; }

    public string MoCrlogin { get; set; } = null!;

    public DateTime MoUpdate { get; set; }

    public string? MoHlpstat { get; set; }

    public string? MoHlpdoco { get; set; }

    public bool MoVdfstat { get; set; }

    public string? MoChgbussrules { get; set; }

    public string? MoUsertblset { get; set; }

    public string? MoRepchg { get; set; }

    public string? MoDatabasechg { get; set; }

    public string? MoNewreq { get; set; }

    public string? MoGlobalchg { get; set; }

    public string? MoPrgname { get; set; }

    public string? MoTestreq { get; set; }

    public string? MoRepissue { get; set; }

    public string? MoExpbehv { get; set; }

    public string? MoOtherinfo { get; set; }

    public string? MoScopewrk { get; set; }

    public bool? MoNetstat { get; set; }

    public int? ValidationReadyBy { get; set; }

    public DateTime? ValidationReadyDate { get; set; }

    public int? AssignForQaBy { get; set; }

    public DateTime? AssignForQaDate { get; set; }

    public int? InQaBy { get; set; }

    public DateTime? InQaDate { get; set; }

    public bool? IsQaRequired { get; set; }

    public int? MoCutoksf { get; set; }

    public DateTime? MoCutokdt { get; set; }

    public virtual ICollection<Sptstlog> Sptstlogs { get; set; } = new List<Sptstlog>();

    public virtual ICollection<Spusrt> Spusrts { get; set; } = new List<Spusrt>();
}
