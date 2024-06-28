using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spusrt
{
    public int UsRecno { get; set; }

    public string UsName { get; set; } = null!;

    public string UsCode { get; set; } = null!;

    public string UsDesc { get; set; } = null!;

    public decimal UsValue1 { get; set; }

    public decimal UsValue2 { get; set; }

    public decimal UsValue3 { get; set; }

    public decimal UsValue4 { get; set; }

    public string UsText1 { get; set; } = null!;

    public string UsText2 { get; set; } = null!;

    public string UsText3 { get; set; } = null!;

    public string UsText4 { get; set; } = null!;

    public string UsMemo1 { get; set; } = null!;

    public string UsMemo2 { get; set; } = null!;

    public string UsMemo3 { get; set; } = null!;

    public string UsMemo4 { get; set; } = null!;

    public string UsComment { get; set; } = null!;

    public int UsMorecno { get; set; }

    public int UsCurecno { get; set; }

    public string UsUplogin { get; set; } = null!;

    public int UsUpsfrn { get; set; }

    public int UsCrsfrn { get; set; }

    public DateTime UsUpdate { get; set; }

    public DateTime UsCrdate { get; set; }

    public string UsCrlogin { get; set; } = null!;

    public virtual SpClient UsCurecnoNavigation { get; set; } = null!;

    public virtual SpModification UsMorecnoNavigation { get; set; } = null!;
}
