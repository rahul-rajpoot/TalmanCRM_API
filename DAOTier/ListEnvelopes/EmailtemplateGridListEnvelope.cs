using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAOTeir.ListEnvelopes
{
    public class EmailtemplateGridListEnvelope : GridListEnvelope
    {
        public EmailtemplateGridListEnvelope(int _totalCount, IEnumerable<Emailtemplate> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Emailtemplate> results { get; set; }
    }
}
