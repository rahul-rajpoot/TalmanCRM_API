
namespace DAOTier.UtilDtos
{
    public class GridFilter
    {
        public GridFilter()
        {

        }
        public GridFilter(string property, string @operator, string value)
        {
            this.property = property;
            this.@operator = @operator;
            this.value = value;
        }

        public string property { get; set; }
        public string @operator { get; set; }
        public string value { get; set; }
    }
}
