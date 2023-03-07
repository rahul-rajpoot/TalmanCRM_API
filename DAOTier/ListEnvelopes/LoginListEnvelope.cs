using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class LoginListEnvelope : GridListEnvelope
    {
        public LoginListEnvelope(int _totalCount, IEnumerable<Login> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<Login> results { get; set; }
    }
}
