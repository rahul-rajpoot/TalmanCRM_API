using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class SpClientSystemListEnvelope : GridListEnvelope
    {
        public SpClientSystemListEnvelope(int _totalCount, IEnumerable<SpClientSystem> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpClientSystem> results { get; set; }
    }
}
