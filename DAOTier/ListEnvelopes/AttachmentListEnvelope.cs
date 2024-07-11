using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class AttachmentListEnvelope : GridListEnvelope
    {
        public AttachmentListEnvelope(int _totalCount, IEnumerable<SpAttachment> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpAttachment> results { get; set; }
    }
}
