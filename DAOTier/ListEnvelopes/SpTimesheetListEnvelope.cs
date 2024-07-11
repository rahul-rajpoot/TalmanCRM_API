using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class SpTimesheetListEnvelope : GridListEnvelope
    {
        public SpTimesheetListEnvelope(int _totalCount, IEnumerable<SpTimesheet> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpTimesheet> results { get; set; }
    }
}
