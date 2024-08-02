using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EntityModel.Models;

public partial class StagingSupportEmail
{
    [Key]
    public int Id { get; set; }
 
    public string OutlookMessageId { get; set; }
    public string? FromEmail { get; set; }

    public string? FromName { get; set; }

    public string? ToEmail { get; set; }

    public string? CcEmail { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public DateTime? StagingTime { get; set; }

    public int? Status { get; set; }

    public bool? IsHtmlContent { get; set; }


    //Navigation property for the attachments
   // public virtual ICollection<StagingSupportEmailAttachment> Attachments { get; set; } 
}
