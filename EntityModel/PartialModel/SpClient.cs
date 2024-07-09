using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace EntityModel.Models
{
    public partial class SpClient
    {
        public string clientNameWithNo
        {
            get { return string.Format("{0} ({1})", this.CuName, this.CuNo); }
        }
    }
}