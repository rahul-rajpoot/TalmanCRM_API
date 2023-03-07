using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class InvoiceListEnvelope : GridListEnvelope
    {
        public InvoiceListEnvelope(int _totalCount, IEnumerable<Invoice> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Invoice> results { get; set; }
    }
}
