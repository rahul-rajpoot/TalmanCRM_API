using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ClientReleaseListEnvelope : GridListEnvelope
    {
        public ClientReleaseListEnvelope(int _totalCount, IEnumerable<SpClientRelease> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpClientRelease> results { get; set; }
    }
}
