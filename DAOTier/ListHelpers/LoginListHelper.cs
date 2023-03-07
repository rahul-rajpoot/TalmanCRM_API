using DAOTeir.ListHelpers;

namespace DAOTier.ListHelpers
{
    public class LoginListHelper : ListHelper
    {
        public int Recno { get; set; }
        public string Loginid { get; set; }
        public string? Password { get; set; }
        public int Securityrole { get; set; }
        public int Status { get; set; }
        public string Name { get; set; }
        public string QuickSearch { get; set; }
    }
}
