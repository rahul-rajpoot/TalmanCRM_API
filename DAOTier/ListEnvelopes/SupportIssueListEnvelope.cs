using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class SupportIssueListEnvelope : GridListEnvelope
    {
        public SupportIssueListEnvelope(int _totalCount, IEnumerable<Supportissue> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Supportissue> results { get; set; }
    }
}
