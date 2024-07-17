using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ContractListEnvelope : GridListEnvelope
    {
        public ContractListEnvelope(int _totalCount, IEnumerable<SpContract> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpContract> results { get; set; }
    }
}
