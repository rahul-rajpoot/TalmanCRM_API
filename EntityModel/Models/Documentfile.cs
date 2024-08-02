using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Documentfile
{
    public int Recno { get; set; }

    public int? ClientRecno { get; set; }

    public string Title { get; set; } = null!;

    public string? FileName { get; set; }

    public string? FileUrl { get; set; }

    public string? FileExtension { get; set; }

    public string? CategoryName { get; set; }

    public DateTime? CreationDate { get; set; }

    public DateTime? LastModifiedDate { get; set; }

    public int? CreatedbyRecno { get; set; }

    public string? CreatedbyName { get; set; }

    public int? FileSize { get; set; }

    public string? Tags { get; set; }

    public int Ispublic { get; set; }

    public bool? Islink { get; set; }

    public int? EntityType { get; set; }
}
