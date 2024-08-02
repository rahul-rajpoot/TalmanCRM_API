using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Setting
{
    public int RecNo { get; set; }

    public string NextInvoiceNumber { get; set; } = null!;
}
