using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SupportissueAttachment
    {
        public int RecNo { get; set; }
        public int SupportissueRecno { get; set; }
        public string Name { get; set; } = null!;
        public byte[] Content { get; set; } = null!;
        public string AttachmentedBy { get; set; } = null!;
        public LocalDateTime Date { get; set; }
    }
}
