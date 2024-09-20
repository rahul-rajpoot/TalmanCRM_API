using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class Emailtemplate
{
    public int Id { get; set; }

    public string? TemplateType { get; set; }

    public string? Name { get; set; }

    public string? Subject { get; set; }

    public string? Events { get; set; }

    public string? ToEmail { get; set; }

    public string? CcEmail { get; set; }

    public string? BccEmail { get; set; }

    public string? Content { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? LastUpdatedBy { get; set; }

    public DateTime? LastUpdated { get; set; }

    public bool IsEnable { get; set; }

    public bool IsDefault { get; set; }
}
