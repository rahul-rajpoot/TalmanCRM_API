using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ClientListEnvelope : GridListEnvelope
    {
        public ClientListEnvelope(int _totalCount, IEnumerable<SpClient> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpClient> results { get; set; }
    }
}
