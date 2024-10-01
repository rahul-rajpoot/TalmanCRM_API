using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class ServiceConfig
{
    public int RecNo { get; set; }

    public string ServiceType { get; set; } = null!;

    public string? ClientId { get; set; }

    public string? CertificatePath { get; set; }

    public string? Users { get; set; }

    public DateTime? LastRunDate { get; set; }

    public DateTime? LastSuccessDate { get; set; }
}
