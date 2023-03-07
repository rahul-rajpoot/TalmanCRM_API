using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class SiteChangeLogListEnvelope : GridListEnvelope
    {
        public SiteChangeLogListEnvelope(int _totalCount, IEnumerable<Sitechangelog> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Sitechangelog> results { get; set; }
    }
}
