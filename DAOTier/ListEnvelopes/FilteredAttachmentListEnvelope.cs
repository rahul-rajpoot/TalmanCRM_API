using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class FilterAttachmentListEnvelope : GridListEnvelope
    {
        public FilterAttachmentListEnvelope(int _totalCount, IEnumerable<FilterAttachment> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<FilterAttachment> results { get; set; }
    }
}
