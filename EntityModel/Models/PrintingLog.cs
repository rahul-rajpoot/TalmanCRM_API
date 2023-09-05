using System;
using System.Collections.Generic;
using NodaTime;

namespace EntityModel.Models
{
    public partial class PrintingLog
    {
        public int LineNo { get; set; }
        public string? Message { get; set; }
        public string? StackTrace { get; set; }
        public LocalDateTime? Time { get; set; }
        public string? Path { get; set; }
    }
}
