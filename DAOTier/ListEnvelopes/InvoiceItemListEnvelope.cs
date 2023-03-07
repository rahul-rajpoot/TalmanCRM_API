using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class InvoiceItemListEnvelope : GridListEnvelope
    {
        public InvoiceItemListEnvelope(int _totalCount, IEnumerable<Invoiceitem> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Invoiceitem> results { get; set; }
    }
}
