using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class InvoiceListEnvelope : GridListEnvelope
    {
        public InvoiceListEnvelope(int _totalCount, IEnumerable<SpInvoice> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpInvoice> results { get; set; }
    }
}
