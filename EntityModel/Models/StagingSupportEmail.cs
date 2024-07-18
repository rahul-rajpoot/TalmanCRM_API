using System;
using System.Collections.Generic;

namespace EntityModel.Models;

public partial class StagingSupportEmail
{
    public int Id { get; set; }

    public string? FromEmail { get; set; }

    public string? FromName { get; set; }

    public string? ToEmail { get; set; }

    public string? ReplyTo { get; set; }

    public string? CcEmail { get; set; }

    public string? BccEmail { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public DateTime? QueueTime { get; set; }

    public int? Status { get; set; }

    public DateTime? SentTime { get; set; }

    public string? SentFailedError { get; set; }

    public int? SentFailCount { get; set; }

    public DateTime? LastFailTime { get; set; }

    public string? TemplateType { get; set; }

    public int? TemplateId { get; set; }

    public DateTime? LastUpdated { get; set; }

    public bool? IsHtmlContent { get; set; }

    public string? CreatedBy { get; set; }
}
