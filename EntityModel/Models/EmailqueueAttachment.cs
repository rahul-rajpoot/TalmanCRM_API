using System;
using System.Collections.Generic;

namespace EntityModel.Models
{
    public partial class EmailqueueAttachment
    {
        public int Id { get; set; }
        public int EmailqueueId { get; set; }
        public string AttachmentName { get; set; } = null!;
        public byte[] AttachmentContent { get; set; } = null!;
    }
}
