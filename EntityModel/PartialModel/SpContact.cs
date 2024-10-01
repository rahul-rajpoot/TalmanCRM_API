using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpContact
    {
        [NotMapped]
        public string? clientName { get; set; }
        [NotMapped]
        public string? ClientNo { get; set; }
        [NotMapped]
        public string regncode { get; set; }

        [NotMapped]
        public string ctry { get; set; }

        [NotMapped]
        public string cuType { get; set; }
        [NotMapped]
        public DateTime? createCtCrdate { get; set; }
        [NotMapped]
        public DateTime? createCtUpdate { get; set; }
        [NotMapped]
        public DateTime? createCtChgdate { get; set; }
        [NotMapped]
        public DateTime? createCtCnfrmdt { get; set; }
        [NotMapped]
        public DateTime? createCtBirthdt { get; set; }
        [NotMapped]
        public bool? ClientStatus { get; set; }
    }
}