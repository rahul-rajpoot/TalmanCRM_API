using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SupportIssueTimelineLog
    {
        public int RecNo { get; set; }
        public long? MasterRecNo { get; set; }
        public long? SubmasterRecNo { get; set; }
        public string? SubmasterName { get; set; }
        public int? ActionType { get; set; }
        public string? ActionTypeName { get; set; }
        public LocalDateTime? CreationDate { get; set; }
        public string? Description { get; set; }
        public string CreatedBy { get; set; } = null!;
    }
}
