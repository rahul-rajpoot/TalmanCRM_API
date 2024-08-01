using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpTimesheet
    {
        [NotMapped]
        public string? StaffnameAvtar { get; set; }
        [NotMapped]
        public string? StaffName { get; set; }
        [NotMapped]

        public string? StartTime { get; set; }
        [NotMapped]
        public string? EndTime { get; set; }
        [NotMapped]
        public string? ClientNameAvtar { get; set; }
        [NotMapped]
        public string? ClientName { get; set; }
        [NotMapped]
        public string? ClientNo { get; set; }
    }
}
