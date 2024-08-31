using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpAttachment
    {
        [NotMapped]
        public string mssrno { get; set; }

        [NotMapped]
        public string msmono { get; set; }
        [NotMapped]
        public byte[] AttachmentContent { get; set; }
        [NotMapped]
        public string FileName { get; set; }
       
    }
    public class FilterAttachment
    {
        public string? mssrno { get; set; }
        public string? msmono { get; set; }
        public DateTime? AtDate { get; set; }

        public string? AtDesc { get; set; }

        public string? FName { get; set; }
    }
}