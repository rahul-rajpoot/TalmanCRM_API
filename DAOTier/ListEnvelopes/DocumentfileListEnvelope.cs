using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class DocumentfileListEnvelope : GridListEnvelope
    {
        public DocumentfileListEnvelope(int _totalCount, IEnumerable<Documentfile> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<Documentfile> results { get; set; }
    }
}
