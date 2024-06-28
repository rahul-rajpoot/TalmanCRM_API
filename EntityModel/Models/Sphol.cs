using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Sphol
{
    public int HoRecno { get; set; }

    public string HoGendesc { get; set; } = null!;

    public string HoCountry { get; set; } = null!;

    public string HoItemid { get; set; } = null!;

    public int HoTsrecno { get; set; }

    public int HoSfrecno { get; set; }

    public int HoUsrsfrn { get; set; }

    public string HoLogin { get; set; } = null!;

    public DateTime HoChgdate { get; set; }

    public string HoUplogin { get; set; } = null!;

    public int HoUpsfrn { get; set; }

    public int HoCrsfrn { get; set; }

    public DateTime HoCrdate { get; set; }

    public DateTime HoUpdate { get; set; }

    public string HoCrlogin { get; set; } = null!;

    public virtual SpStaff HoSfrecnoNavigation { get; set; } = null!;

    public virtual SpTimesheet HoTsrecnoNavigation { get; set; } = null!;
}
