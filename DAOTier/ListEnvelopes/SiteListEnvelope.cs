using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class SiteListEnvelope : GridListEnvelope
    {
        public SiteListEnvelope(int _totalCount, IEnumerable<Site> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Site> results { get; set; }
    }
}
