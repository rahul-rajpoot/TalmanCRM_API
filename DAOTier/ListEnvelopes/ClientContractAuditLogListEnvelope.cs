using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ClientContractAuditLogListEnvelope : GridListEnvelope
    {
        public ClientContractAuditLogListEnvelope(int _totalCount, IEnumerable<ClientContractAuditLog> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<ClientContractAuditLog> results { get; set; }
    }
}
