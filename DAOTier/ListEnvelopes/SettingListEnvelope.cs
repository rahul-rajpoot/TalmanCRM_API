using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class SettingListEnvelope : GridListEnvelope
    {
        public SettingListEnvelope(int _totalCount, IEnumerable<Setting> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Setting> results { get; set; }
    }
}
