using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SpUserTable
{
    public string UtName { get; set; } = null!;

    public decimal UtSeq { get; set; }

    public string? UtCode { get; set; }

    public string UtDesc { get; set; } = null!;

    public decimal UtValue1 { get; set; }

    public decimal UtValue2 { get; set; }

    public string? UtText1 { get; set; }

    public string? UtText2 { get; set; }

    public string? UtText3 { get; set; }

    public string? UtText4 { get; set; }

    public string? UtDocode { get; set; }

    public decimal UtValue3 { get; set; }

    public decimal UtValue4 { get; set; }

    public DateTime UtChgdate { get; set; }

    public string? UtChguser { get; set; }

    public string UtMemo1 { get; set; } = null!;

    public string UtMemo2 { get; set; } = null!;

    public string UtMemo3 { get; set; } = null!;

    public string UtMemo4 { get; set; } = null!;

    public int UtRecno { get; set; }

    public string? UtUplogin { get; set; }

    public int UtUpsfrn { get; set; }

    public int UtCrsfrn { get; set; }

    public DateTime UtUpdate { get; set; }

    public DateTime UtCrdate { get; set; }

    public string? UtCrlogin { get; set; }

    public int? UtType { get; set; }

    public string? UtStatus { get; set; }
}
