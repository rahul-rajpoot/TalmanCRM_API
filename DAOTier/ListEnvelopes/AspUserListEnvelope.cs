using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class AspUserListEnvelope : GridListEnvelope
    {
        public AspUserListEnvelope(int _totalCount, IEnumerable<AspUser> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<AspUser> results { get; set; }
    }
}
