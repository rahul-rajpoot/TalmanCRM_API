using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class SystemListEnvelope : GridListEnvelope
    {
        public SystemListEnvelope(int _totalCount, IEnumerable<SpSystemTable> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpSystemTable> results { get; set; }
    }
}
