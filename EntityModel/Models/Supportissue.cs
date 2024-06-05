using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class Supportissue
    {
        public int Recno { get; set; }
        public string SiteId { get; set; } = null!;
        public int Issuetype { get; set; }
        public int Priority { get; set; }
        public string Reportedby { get; set; } = null!;
        public string Assignedto { get; set; } = null!;
        public string Loggedby { get; set; } = null!;
        public LocalDateTime Loggedon { get; set; }
        public int Status { get; set; }
        public string? Description { get; set; }
        public int Totalsupporttime { get; set; }
        public int Totalbillabletime { get; set; }
        public string? Resolution { get; set; }
        public string? Subject { get; set; }
        public string? Summary { get; set; }
        public string? FirstRespondedBy { get; set; }
        public string? Attachedissue { get; set; }
    }
}
