using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Emailtemplate
    {
        public int Id { get; set; }
        public string? TemplateType { get; set; }
        public string? Name { get; set; }
        public string? Subject { get; set; }
        public string? ToEmail { get; set; }
        public string? CcEmail { get; set; }
        public string? BccEmail { get; set; }
        public string? Content { get; set; }
        public string? CreatedBy { get; set; }
        public LocalDateTime? CreatedDate { get; set; }
        public string? LastUpdatedBy { get; set; }
        public LocalDateTime? LastUpdated { get; set; }
        public short IsEnable { get; set; }
        public short IsDefault { get; set; }
    }
}
