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
        [NotMapped]
        public bool? ChackboxReadonly { get; set; }
        [NotMapped]
        public DateTime? createcoCrdate { get; set; }
        [NotMapped]
        public DateTime? createcoEndate { get; set; }
        [NotMapped]
        public DateTime? createcoSentd { get; set; }
        [NotMapped]
        public DateTime? createcoStdate { get; set; }
        [NotMapped]
        public DateTime? createcoUpdate { get; set; }
    }
}