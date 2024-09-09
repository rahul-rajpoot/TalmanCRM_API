using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class LoginOwner
{
    public int RecNo { get; set; }

    public int? LoginId { get; set; }

    public int? EntityRecNo { get; set; }
}
