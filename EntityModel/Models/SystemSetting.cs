using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class SystemSetting
{
    public int RecNo { get; set; }

    public bool? IsLiveMode { get; set; }
}
