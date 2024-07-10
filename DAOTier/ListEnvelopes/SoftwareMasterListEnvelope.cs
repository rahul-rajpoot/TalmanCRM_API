using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class SoftwareMasterListEnvelope : GridListEnvelope
    {
        public SoftwareMasterListEnvelope(int _totalCount, IEnumerable<SpSoftwareMaster> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpSoftwareMaster> results { get; set; }
    }
}
