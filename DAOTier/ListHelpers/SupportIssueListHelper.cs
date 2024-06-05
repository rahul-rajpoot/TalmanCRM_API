using DAOTeir.ListHelpers;
using NodaTime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListHelpers
{
    public class SupportIssueListHelper : ListHelper
    {
        public int Recno { get; set; }
        public string SiteId { get; set; }
        public string Summary { get; set; }
        public int Issuetype { get; set; }
        public int Priority { get; set; }
        public string Reportedby { get; set; }
        public string? Assignedto { get; set; }
        public long Loggedby { get; set; }
        public string? FirstRespondedBy { get; set; }
        public LocalDateTime Loggedon { get; set; }
        public int Status { get; set; }
        public string? Description { get; set; }
        public int Totalsupporttime { get; set; }
        public int Totalbillabletime { get; set; }
        public string? Resolution { get; set; }
        public string Subject { get; set; }
        public string? QuickSearch { get; set; }
        public bool? DeletedIssue { get; set; }
        public int? AttachedIssue { get; set; }
    }
}
