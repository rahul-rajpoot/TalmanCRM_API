using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class PaymentListEnvelope : GridListEnvelope
    {
        public PaymentListEnvelope(int _totalCount, IEnumerable<Payment> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<Payment> results { get; set; }
    }
}
