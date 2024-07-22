using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ModSrLinkListEnvelope : GridListEnvelope
    {
        public ModSrLinkListEnvelope(int _totalCount, IEnumerable<SpModSrLink> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpModSrLink> results { get; set; }
    }
}
