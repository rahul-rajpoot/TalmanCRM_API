using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Spsupp
{
    public int SuRecno { get; set; }

    public string SuName { get; set; } = null!;

    public string SuUrl { get; set; } = null!;

    public string SuContact { get; set; } = null!;

    public string SuAccno { get; set; } = null!;

    public decimal SuDeliv { get; set; }

    public string SuEmail { get; set; } = null!;

    public string SuUserno { get; set; } = null!;

    public string SuPhone { get; set; } = null!;

    public string SuFax { get; set; } = null!;

    public int SuUpsfrn { get; set; }

    public string SuUplogin { get; set; } = null!;

    public int SuCrsfrn { get; set; }

    public string SuCrlogin { get; set; } = null!;

    public DateTime SuUpdate { get; set; }

    public DateTime SuCrdate { get; set; }

    public virtual ICollection<Spord> Spords { get; set; } = new List<Spord>();
}
