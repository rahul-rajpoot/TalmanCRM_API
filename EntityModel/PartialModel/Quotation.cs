using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntityModel.Models;

public partial class Quotation
{
    [NotMapped]
    public string ClientName { get;set; }
    [NotMapped]
    public string CreatedByName { get; set; }
    [NotMapped]
    public string program { get; set; }
    [NotMapped]
    public string contactName { get; set; }
    [NotMapped]
    public string reviewbyName { get; set; }
}
