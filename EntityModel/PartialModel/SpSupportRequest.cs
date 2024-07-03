using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpSupportRequest
    {        
        [NotMapped]
        public string clientCuNo { get; set; }
        [NotMapped]
        public string loggedBy { get; set; }
        [NotMapped]
        public string assingTo { get; set; }
        [NotMapped]
        public string project { get; set; }
    }
}