using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class UserListEnvelope : GridListEnvelope
    {
        public UserListEnvelope(int _totalCount, IEnumerable<SpUserTable> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpUserTable> results { get; set; }
    }
}
