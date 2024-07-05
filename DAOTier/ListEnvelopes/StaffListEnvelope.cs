using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class StaffListEnvelope : GridListEnvelope
    {
        public StaffListEnvelope(int _totalCount, IEnumerable<SpStaff> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpStaff> results { get; set; }
    }
}
