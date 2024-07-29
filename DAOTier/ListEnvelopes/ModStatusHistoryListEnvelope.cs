using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ModStatusHistoryListEnvelope : GridListEnvelope
    {
        public ModStatusHistoryListEnvelope(int _totalCount, IEnumerable<SpModStatusHistory> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpModStatusHistory> results { get; set; }
    }
}
