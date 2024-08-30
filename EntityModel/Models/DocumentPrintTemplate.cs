using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class DocumentPrintTemplate
{
    public int RecNo { get; set; }

    public string? Name { get; set; }

    public string? Type { get; set; }

    public string? Description { get; set; }

    public int? IsDefault { get; set; }

    public int? Selected { get; set; }

    public byte[]? TemplateFileBody { get; set; }
}
