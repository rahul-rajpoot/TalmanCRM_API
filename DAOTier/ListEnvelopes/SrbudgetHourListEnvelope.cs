using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class SrbudgetHourListEnvelope : GridListEnvelope
    {
        public SrbudgetHourListEnvelope(int _totalCount, IEnumerable<SpSrbudgetHour> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpSrbudgetHour> results { get; set; }
    }
}
