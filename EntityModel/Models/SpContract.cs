using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpContract
{
    public int CoRecno { get; set; }

    public int CoCurecno { get; set; }

    public string CoName { get; set; } = null!;

    public DateTime CoStdate { get; set; }

    public DateTime CoEndate { get; set; }

    public string CoType { get; set; } = null!;

    public decimal CoValue { get; set; }

    public string CoCurr { get; set; } = null!;

    public bool CoGstflag { get; set; }

    public decimal CoInvamt { get; set; }

    public string CoInvfreq { get; set; } = null!;

    public string CoInvmnth { get; set; } = null!;

    public string CoRvwmnth { get; set; } = null!;

    public decimal CoRvwrate { get; set; }

    public int CoUsers { get; set; }

    public decimal CoUserfee { get; set; }

    public int CoSupphrs { get; set; }

    public DateTime? CoLrvwdate { get; set; }

    public int CoRvwsfrn { get; set; }

    public string CoInvtext { get; set; } = null!;

    public DateTime CoUpdate { get; set; }

    public string CoUplogin { get; set; } = null!;

    public DateTime CoCrdate { get; set; }

    public string CoCrlogin { get; set; } = null!;

    public int CoCrsfrn { get; set; }

    public int CoUpsfrn { get; set; }

    public int CoSntsfrn { get; set; }

    public DateTime CoSentd { get; set; }

    public decimal CoUseryr { get; set; }

    public int CoDbs { get; set; }

    public decimal CoDbfee { get; set; }

    public decimal CoDbyr { get; set; }

    public bool? CoActflg { get; set; }

    public decimal? NewAdditionalDbFee { get; set; }

    public int? NewLicnDbCount { get; set; }

    public string? InvoiceNo { get; set; }

    public DateTime? PaidUpTo { get; set; }

    public string? NextInvoiceNo { get; set; }

    public DateTime? NextInvoiceIssueDate { get; set; }
}
