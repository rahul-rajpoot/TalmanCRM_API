using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class LoginOwner
{
    public int RecNo { get; set; }

    public string LoginId { get; set; } = null!;

    public int? EntityRecNo { get; set; }
}
