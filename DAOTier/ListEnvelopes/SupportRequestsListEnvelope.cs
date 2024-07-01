using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class SupportRequestsListEnvelope : GridListEnvelope
    {
        public SupportRequestsListEnvelope(int _totalCount, IEnumerable<SpSupportRequest> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpSupportRequest> results { get; set; }
    }
}
