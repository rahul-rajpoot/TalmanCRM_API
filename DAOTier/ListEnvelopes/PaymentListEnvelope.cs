using DAOTeir.ListEnvelopes;
using EntityModel.Models;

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
