using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class SmsSummaryListEnvelope : GridListEnvelope
    {
        public SmsSummaryListEnvelope(int _totalCount, IEnumerable<SmsSummary> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<SmsSummary> results { get; set; }
    }
}
