using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class EmailTemplateListEnvelope : GridListEnvelope
    {
        public EmailTemplateListEnvelope(int _totalCount, IEnumerable<Emailtemplate> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<Emailtemplate> results { get; set; }
    }
}
