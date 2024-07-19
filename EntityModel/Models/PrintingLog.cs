using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class PrintingLog
{
    public int LineNo { get; set; }

    public string? Message { get; set; }

    public string? StackTrace { get; set; }

    public DateTime? Time { get; set; }

    public string? Path { get; set; }
}
