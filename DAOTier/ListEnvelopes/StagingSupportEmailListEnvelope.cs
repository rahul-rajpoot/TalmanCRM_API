using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class StagingSupportEmailListEnvelope : GridListEnvelope
    {
        public StagingSupportEmailListEnvelope(int _totalCount, IEnumerable<StagingSupportEmail> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<StagingSupportEmail> results { get; set; }
    }
}
