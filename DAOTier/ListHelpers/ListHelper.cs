using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace DAOTeir.ListHelpers
{
    public class ListHelper
    {
        public static readonly String ORDERBYFLOW_ASC = "ASC";

        public static readonly String ORDERBYFLOW_DESC = "DESC";

        public int page { get; set; }
        public int start { get; set; }
        public int limit { get; set; }
        private string sortBuffer { get; set; }
        public string direction { get; set; }
        public string orderByParam { get; set; }
        public string orderByFlow { get; set; }
        public string filter { get; set; }
        public int startRowNo { get; set; }
        public string restrictionType { get; set; }
        public List<string> restrictions { get; set; }
        public string advancedFilters { get; set; }

        public int pageSize
        {
            get
            {
                if (limit != 0) return limit;
                return 20;
            }
        }

        public int pageNumber
        {
            get
            {
                if (page != 0) return page;

                if (startRowNo < pageSize)
                {
                    return 1;
                }
                return startRowNo / pageSize;
            }
        }

        public String sort
        {
            get
            {
                return this.sortBuffer;
            }
            set
            {
                if (!String.IsNullOrEmpty(value))
                {
                    dynamic data = JObject.Parse("{Sorts: " + value + "}");
                    this.orderByParam = data["Sorts"][0]["property"];
                    this.orderByFlow = data["Sorts"][0]["direction"];

                    this.sortBuffer = value;
                }
            }
        }

        public bool isSortOrderDescending
        {
            get
            {
                if (!String.IsNullOrEmpty(direction))
                {
                    return (!String.IsNullOrEmpty(direction)) && orderByFlow.Equals(ListHelper.ORDERBYFLOW_DESC) ? true : false;
                }
                return (!String.IsNullOrEmpty(orderByFlow)) && orderByFlow.Equals(ListHelper.ORDERBYFLOW_DESC) ? true : false;
            }
        }


    }
}