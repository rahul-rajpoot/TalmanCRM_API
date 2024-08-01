using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class InvoiceItemListEnvelope : GridListEnvelope
    {
        public InvoiceItemListEnvelope(int _totalCount, IEnumerable<InvoiceItem> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<InvoiceItem> results { get; set; }
    }
}
