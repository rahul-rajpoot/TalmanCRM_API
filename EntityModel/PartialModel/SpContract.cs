using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpContract
    {
        [NotMapped]
        public List<AspUser?> licencUserList { get; set; }
    }
}