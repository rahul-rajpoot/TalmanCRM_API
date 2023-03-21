using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class StateListEnvelope : GridListEnvelope
    {
        public StateListEnvelope(int _totalCount, IEnumerable<State> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<State> results { get; set; }
    }
}
