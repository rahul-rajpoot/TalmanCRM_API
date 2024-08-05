using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpClient
    {
        [NotMapped]
        public string clientNameWithNo
        {
            get { return string.Format("{0} ({1})", this.CuName, this.CuNo); }
        }
        [NotMapped]
        public string system { get; set; }

        [NotMapped]
        public bool? obslute { get; set; }

        [NotMapped]
        public bool? Selected { get; set; }
        [NotMapped]
        public bool? ChackboxReadonly { get; set; }
    }
}