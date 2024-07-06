using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ProjectListEnvelope : GridListEnvelope
    {
        public ProjectListEnvelope(int _totalCount, IEnumerable<SpProject> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }
        public IEnumerable<SpProject> results { get; set; }
    }
}
