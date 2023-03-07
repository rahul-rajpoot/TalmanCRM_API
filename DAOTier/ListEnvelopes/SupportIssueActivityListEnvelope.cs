using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class SupportIssueActivityListEnvelope : GridListEnvelope
    {
        public SupportIssueActivityListEnvelope(int _totalCount, IEnumerable<Supportissueactivity> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Supportissueactivity> results { get; set; }
    }
}
