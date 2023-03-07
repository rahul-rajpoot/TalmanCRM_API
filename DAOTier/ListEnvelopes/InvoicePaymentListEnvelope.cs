using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class InvoicePaymentListEnvelope : GridListEnvelope
    {
        public InvoicePaymentListEnvelope(int _totalCount, IEnumerable<InvoicePayment> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<InvoicePayment> results { get; set; }
    }
}
