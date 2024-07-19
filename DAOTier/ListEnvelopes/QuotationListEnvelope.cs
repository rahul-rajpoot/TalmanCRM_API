using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class QuotationListEnvelope : GridListEnvelope
    {
        public QuotationListEnvelope(int _totalCount, IEnumerable<Quotation> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<Quotation> results { get; set; }
    }
}
