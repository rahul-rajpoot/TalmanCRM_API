using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpContact
    {
        [NotMapped]
        public string client { get; set; }

        [NotMapped]
        public string regncode { get; set; }

        [NotMapped]
        public string ctry { get; set; }

        [NotMapped]
        public string SysType { get; set; }
    }
}