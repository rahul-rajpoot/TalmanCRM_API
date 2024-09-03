using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class SpSrstatusHistoryListEnvelope : GridListEnvelope
    {
        public SpSrstatusHistoryListEnvelope(int _totalCount, IEnumerable<SpSrstatusHistory> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpSrstatusHistory> results { get; set; }
    }
}
