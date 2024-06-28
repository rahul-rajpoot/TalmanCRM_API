using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class CodeVersion
{
    public int CvRecno { get; set; }

    public string CvName { get; set; } = null!;

    public string CvVersion { get; set; } = null!;

    public string CvType { get; set; } = null!;

    public DateTime CvUpdate { get; set; }

    public string CvUplogin { get; set; } = null!;

    public DateTime CvCrdate { get; set; }

    public string CvCrlogin { get; set; } = null!;
}
