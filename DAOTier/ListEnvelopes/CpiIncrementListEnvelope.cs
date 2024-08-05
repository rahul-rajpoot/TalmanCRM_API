using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class CpiIncrementListEnvelope : GridListEnvelope
    {
        public CpiIncrementListEnvelope(int _totalCount, IEnumerable<CpiIncrement> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<CpiIncrement> results { get; set; }
    }
}
