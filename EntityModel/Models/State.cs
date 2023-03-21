using System;
using System.Collections.Generic;

namespace EntityModel.Models
{
    public partial class State
    {
        public int Id { get; set; }
        public string? Suburb { get; set; }
        public string? Postcode { get; set; }
        public string? State1 { get; set; }
        public string? Country { get; set; }
        public string? LocCode { get; set; }
        public string? Depot { get; set; }
    }
}
