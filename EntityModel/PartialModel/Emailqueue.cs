using NodaTime;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EntityModel.Models
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public partial class Emailqueue
    {
        [NotMapped]
        public List<EmailqueueAttachment> AttachmentList { get; set; }
    }
}
