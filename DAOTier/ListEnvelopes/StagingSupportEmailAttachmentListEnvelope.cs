using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class StagingSupportEmailAttachmentListEnvelope : GridListEnvelope
    {
        public StagingSupportEmailAttachmentListEnvelope(int _totalCount, IEnumerable<StagingSupportEmailAttachment> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<StagingSupportEmailAttachment> results { get; set; }
    }
}
