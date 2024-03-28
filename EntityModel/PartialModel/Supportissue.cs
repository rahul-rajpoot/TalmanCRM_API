using System;
using System.Collections.Generic;
using NodaTime;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityModel.Models
{
    public partial class Supportissue
    {
        [NotMapped]
        public string? LogBy { get; set; }
        [NotMapped]
        public string? AssignName { get; set; }
        [NotMapped]
        public List<SupportissueAttachment> AttachmentList { get; set; }
        [NotMapped]
        public string? Site { get; set; }
        [NotMapped]
        public string? SiteIdWithCompany { get; set; }

    }
}