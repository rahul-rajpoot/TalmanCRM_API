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
        [NotMapped]
        public int IsShow { get; set; }
        [NotMapped]
        public string? ActionByName { get; set; }
        [NotMapped]
        public string? ClientName { get; set; }

    }
    public partial class AuditLog
    {
        [NotMapped]
        public string? Entity { get; set; }
        [NotMapped]
        public string? Action { get; set; }
        [NotMapped]
        public string? ContractAction { get; set; }
        [NotMapped]
        public string? ActionBy { get; set; }
        [NotMapped]
        public string? PrevValue { get; set; }
        [NotMapped]
        public string? NewValue { get; set; }
        [NotMapped]
        public string? ClientName { get; set; }
    }
}
