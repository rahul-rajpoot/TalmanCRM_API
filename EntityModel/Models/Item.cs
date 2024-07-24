using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Item
{
    public int RecNo { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal UnitPriceExTax { get; set; }

    public int Status { get; set; }
}
