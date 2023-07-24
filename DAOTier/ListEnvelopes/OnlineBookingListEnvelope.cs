using DAOTeir.ListEnvelopes;
using EntityModel.Models;

namespace DAOTier.ListEnvelopes
{
    public class OnlineBookingListEnvelope : GridListEnvelope
    {
        public OnlineBookingListEnvelope(int _totalCount, IEnumerable<OnlineBooking> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<OnlineBooking> results { get; set; }
    }
}
