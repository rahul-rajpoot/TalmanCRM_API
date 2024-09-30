using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityModel.Models
{
    public partial class Quotation
    {
        [NotMapped]
        public string ClientName { get; set; }
        [NotMapped]
        public string CreatedByName { get; set; }
        [NotMapped]
        public string program { get; set; }
        [NotMapped]
        public string contactName { get; set; }
        [NotMapped]
        public string ctName { get; set; }
        [NotMapped]
        public string reviewbyName { get; set; }
        [NotMapped]
        public List<QuoteAuditLog>? quoteAuditLogs { get; set; }
        public string StatusDesc(int? status)
        {
            if (status == 1) return "Draft";
            if (status == 2) return "Send for Approval";
            if (status == 3) return "Approved";
            if (status == 4) return "Send to Client";
            if (status == 5) return "Rejected";
            if (status == 6) return "Accepted";
            if (status == 7) return "Canceled";
            if (status == 8) return "Expired";
            return null;
        }
        [NotMapped]
        public string SRNo { get; set; }
        [NotMapped]
        public string SrTitle { get; set; }
        [NotMapped]
        public string ModNo { get; set; }
        [NotMapped]
        public string ModTitle { get; set; }
        [NotMapped]
        public string AccepetdByName { get; set; }

        [NotMapped]
        public string QuoteDescWithNo
        {
            get { return string.Format("{0} ({1})", this.Title, this.QuoteNo); }
        }
        [NotMapped]
        public string? Confirm { get; set; }
    }

    public class UpdateQuoteWithModObject
    {
        public int modRecNo { get; set; }
        public int quotRecNo { get; set; }
    }

}