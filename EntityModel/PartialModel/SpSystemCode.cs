using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpClientSystem
    {

        [NotMapped]
        public string ClientName { get; set; }
        [NotMapped]
        public string ClientCode { get; set; }
        [NotMapped]
        public string ApplicationCode { get; set; }  
        [NotMapped]
        public string ApplicationDesc { get; set; }
        [NotMapped]
        public string SystemTypeDesc { get; set; }

    }
}