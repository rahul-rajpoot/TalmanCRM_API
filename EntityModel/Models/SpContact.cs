using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpContact
{
    public string? CtSalut { get; set; }

    public string CtName { get; set; } = null!;

    public string? CtPostn { get; set; }

    public bool CtMainF { get; set; }

    public bool CtObsolF { get; set; }

    public DateTime CtBirthdt { get; set; }

    public string CtEmail { get; set; } = null!;

    public string? CtEmail2 { get; set; }

    public string? CtMobile { get; set; }

    public string? CtFax { get; set; }

    public string? CtAdd1 { get; set; }

    public string? CtAdd2 { get; set; }

    public string? CtTown { get; set; }

    public string? CtState { get; set; }

    public string? CtPostcde { get; set; }

    public string? CtCtry { get; set; }

    public bool CtPaddflg { get; set; }

    public string CtComment { get; set; } = null!;

    public string? CtTelno { get; set; }

    public bool CtMangmt { get; set; }

    public int CtRecno { get; set; }

    public int CtCurecno { get; set; }

    public DateTime CtChgdate { get; set; }

    public bool CtXmasflg { get; set; }

    public string CtItemid { get; set; } = null!;

    public string? CtCrm { get; set; }

    public DateTime CtCnfrmdt { get; set; }

    public bool CtNewsltr { get; set; }

    public bool CtAccflg { get; set; }

    public string? CtUplogin { get; set; }

    public int CtUpsfrn { get; set; }

    public int CtCrsfrn { get; set; }

    public DateTime CtCrdate { get; set; }

    public DateTime CtUpdate { get; set; }

    public string? CtCrlogin { get; set; }

    public string? CtWebdnn { get; set; }

    public bool CtManflg { get; set; }

    public string? CtCrmlogid { get; set; }

    public string? CtCrmpaswrd { get; set; }

    public int? CtCrmstatus { get; set; }

    public string? CtTalmanlogid { get; set; }

    public string? CtTalmanpaswrd { get; set; }

    public int? CtTalmanstatus { get; set; }

    public DateOnly? CtDiscdate { get; set; }

    public string? CtDiscby { get; set; }

    public DateOnly? CtEditcdate { get; set; }

    public string? CtEditcby { get; set; }

    public DateOnly? CtGrantcdate { get; set; }

    public string? CtGrantby { get; set; }

    public bool? CtCrmstatusf { get; set; }

    public bool? CtTalmanstatusf { get; set; }

    public virtual ICollection<SpReportsEmailList> SpReportsEmailLists { get; set; } = new List<SpReportsEmailList>();
}
