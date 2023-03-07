namespace DAOTier.UtilDtos
{
    public class AuthPrivilages
    {
        public long recNo { get; set; }
        public string loginid { get; set; }
        public string authToken { get; set; }
        public string name { get; set; }
        public int securityrole { get; set; }
        public int status { get; set; }
    }
}