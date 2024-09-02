using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class ClientContractAuditLog
    {
        [NotMapped]
        public List<AuditLog>? ActionList { get; set; }
        
    }
    public partial class AuditLog
    {
        [NotMapped]
        public int Id { get; set; }
        [NotMapped]
        public string? Action { get; set; }
        [NotMapped]
        public string? Entity { get; set; }
        [NotMapped]
        public decimal? PrevFee { get; set; }
        [NotMapped]
        public decimal? NewFee { get; set; }
        [NotMapped]
        public int? PrevSupportIncluded { get; set; }
        [NotMapped]
        public int? NewSupportIncluded { get; set; }
        [NotMapped]
        public int? PrevLicencedUsers { get; set; }
        [NotMapped]
        public int? NewLicencedUsers { get; set; }
        [NotMapped]
        public int? PrevLicencedDbs { get; set; }
        [NotMapped]
        public int? NewLicencedDbs { get; set; }
        [NotMapped]
        public int? PrevLicencedDbsFee { get; set; }
        [NotMapped]
        public int? NewLicencedDbsFee { get; set; }
        [NotMapped]
        public string? PrevInvoicePrequency { get; set; }
        [NotMapped]
        public string? NewInvoicePrequency { get; set; }
        [NotMapped]
        public string? PrevAnniversaryMonth { get; set; }
        [NotMapped]
        public string? NewAnniversaryMonth { get; set; }

    }
}
