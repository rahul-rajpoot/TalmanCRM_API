using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityModel.Models
{
    public class FileRequest
    {
        public string Filename { get; set; }=null!;
        public string FileContent { get; set; } = null!;
        public int recNo { get; set; }

    }
}
