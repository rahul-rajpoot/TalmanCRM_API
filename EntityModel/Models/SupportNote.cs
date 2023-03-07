using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SupportNote
    {
        public int RecNo { get; set; }
        public long? SupportRecno { get; set; }
        public string? Note { get; set; }
        public Instant CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? Title { get; set; }
    }
}
