using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class CpiIncreementListEnvelope : GridListEnvelope
    {
        public CpiIncreementListEnvelope(int _totalCount, IEnumerable<CpiIncreement> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<CpiIncreement> results { get; set; }
    }
}
