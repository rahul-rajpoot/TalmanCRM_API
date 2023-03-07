using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SupportNote
    {
        [NotMapped]
        public string avatarInitialCreated { get; set; }

        [NotMapped]
        public string avatarInitialModified { get; set; }

        [NotMapped]
        public string viewNote { get; set; }

        [NotMapped]
        public string? dateCreated { get; set; }
    }
}