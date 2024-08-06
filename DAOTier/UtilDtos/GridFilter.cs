
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAOTier.UtilDtos
{
    public class GridFilter
    {
      
        public GridFilter(string property, string @operator, string value, DateTime? date = null)
        {
            this.property = property;
            this.@operator = @operator;
            this.value = value;
            this.date = date;
        }

        public string property { get; set; }
        public string @operator { get; set; }
        public string value { get; set; }
        public DateTime? date { get; set; }

    }
}
