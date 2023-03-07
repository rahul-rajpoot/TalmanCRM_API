using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class SiteContactDetailListEnvelope : GridListEnvelope
    {
        public SiteContactDetailListEnvelope(int _totalCount, IEnumerable<Sitecontactdetail> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Sitecontactdetail> results { get; set; }
    }
}
