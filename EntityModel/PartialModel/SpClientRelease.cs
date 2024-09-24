using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpClientRelease
    {

        [NotMapped]
        public string mrGendesc { get; set; }
        [NotMapped]
        public string cuName { get; set; }
        [NotMapped]
        public string cuNo { get; set; }
        [NotMapped]
        public string mrRelno { get; set; }
        [NotMapped]
        public string sfNo { get; set; }
        [NotMapped]
        public DateTime createcrEtdate { get; set; }
        [NotMapped]
        public DateTime createcrEldate { get; set; }
        [NotMapped]
        public DateTime createcrAtdate { get; set; }
        [NotMapped]
        public DateTime createcrAldate { get; set; }
        [NotMapped]
        public DateTime createcrCrdate { get; set; }

        [NotMapped]
        public List<SpClient> clientList { get; set; }

        [NotMapped]
        public string liveByOption { get; set; }

        [NotMapped]
        public string releasedInstalledBy { get; set; }

        //[NotMapped]
        //public string sendBy { get; set; }

        [NotMapped]
        public bool contractType { get; set; }
        [NotMapped]
        public string MajorReleaseRelno { get; set; }

    }
}