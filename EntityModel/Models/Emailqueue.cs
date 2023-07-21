using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Emailqueue
    {
        public int Id { get; set; }
        public string? FromEmail { get; set; }
        public string? FromName { get; set; }
        public string ToEmail { get; set; } = null!;
        public string? ReplyTo { get; set; }
        public string? CcEmail { get; set; }
        public string? BccEmail { get; set; }
        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;
        public LocalDateTime? QueueTime { get; set; }
        public int Status { get; set; }
        public LocalDateTime? SentTime { get; set; }
        public string? SentFailedError { get; set; }
        public int SentFailCount { get; set; }
        public LocalDateTime? LastFailTime { get; set; }
        public string? TemplateType { get; set; }
        public long? TemplateId { get; set; }
        public short IsHtmlContent { get; set; }
        public string? CreatedBy { get; set; }
    }
}
