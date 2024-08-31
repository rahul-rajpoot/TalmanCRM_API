using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class DocumentPrintTemplatesListEnvelope : GridListEnvelope
    {
        public DocumentPrintTemplatesListEnvelope(int _totalCount, IEnumerable<DocumentPrintTemplate> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<DocumentPrintTemplate> results { get; set; }
    }
}
