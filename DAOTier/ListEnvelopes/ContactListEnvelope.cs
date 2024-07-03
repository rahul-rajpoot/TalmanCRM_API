using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ContactListEnvelope : GridListEnvelope
    {
        public ContactListEnvelope(int _totalCount, IEnumerable<SpContact> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpContact> results { get; set; }
    }
}
