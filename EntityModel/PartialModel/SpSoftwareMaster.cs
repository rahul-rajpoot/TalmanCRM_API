using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpSoftwareMaster
    {
            [NotMapped]
            public string smcode { get; set; }
            [NotMapped]
            public string tfownsfrn { get; set; }
            [NotMapped]
            public string tflcksfrn { get; set; }

     }
}
