using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessTeir.Framework.Utils
{
    public class SignedInUserPrivilege
    {        
        public int recno { get; set; }
        public string? loginId { get; set; }
        public String name { get; set; }
        public String authToken { get; set; }
        public String userType { get; set; }
        public int loginRecno { get; set; }
        public byte[]? UserImage { get; set; }
    }
}
