using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ApplicationListEnvelope : GridListEnvelope
    {
        public ApplicationListEnvelope(int _totalCount, IEnumerable<SpApplication> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpApplication> results { get; set; }
    }
}
