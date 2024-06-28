using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spodet
{
    public int OdRecno { get; set; }

    public int OdOrrecno { get; set; }

    public int OdCurecno { get; set; }

    public int OdSfrecno { get; set; }

    public string OdGendesc { get; set; } = null!;

    public string OdDetdesc { get; set; } = null!;

    public DateTime OdDelin { get; set; }

    public DateTime OdDelout { get; set; }

    public decimal OdCost { get; set; }

    public decimal OdGstin { get; set; }

    public decimal OdDelcost { get; set; }

    public decimal OdDelgst { get; set; }

    public DateTime OdCandate { get; set; }

    public bool OdCharge { get; set; }

    public string OdIninvno { get; set; } = null!;

    public int OdInrecno { get; set; }

    public int OdUpsfrn { get; set; }

    public string OdUplogin { get; set; } = null!;

    public int OdCrsfrn { get; set; }

    public string OdCrlogin { get; set; } = null!;

    public DateTime OdUpdate { get; set; }

    public DateTime OdCrdate { get; set; }

    public virtual SpClient OdCurecnoNavigation { get; set; } = null!;

    public virtual SpInvoice OdInrecnoNavigation { get; set; } = null!;

    public virtual Spord OdOrrecnoNavigation { get; set; } = null!;

    public virtual SpStaff OdSfrecnoNavigation { get; set; } = null!;
}
