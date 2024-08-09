using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityModel.Models;

public partial class StagingSupportEmail
{
    [NotMapped]
    public List<StagingSupportEmailAttachment> stagingSupportEmailAttachments { get; set; }
}
