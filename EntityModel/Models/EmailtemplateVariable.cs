using System;
using System.Collections.Generic;

namespace EntityModel.Models
{
    public partial class EmailtemplateVariable
    {
        public int Id { get; set; }
        public string? TemplateType { get; set; }
        public string? Name { get; set; }
        public string? DefaultValue { get; set; }
        public short IsEnable { get; set; }
    }
}
