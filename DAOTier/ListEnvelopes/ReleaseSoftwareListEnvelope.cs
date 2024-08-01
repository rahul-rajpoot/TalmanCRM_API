using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ReleaseSoftwareListEnvelope : GridListEnvelope
    {
        public ReleaseSoftwareListEnvelope(int _totalCount, IEnumerable<SpReleaseSoftware> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpReleaseSoftware> results { get; set; }
    }
}
