using DAOTeir.ListEnvelopes;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.ListEnvelopes
{
    public class ItemListEnvelope : GridListEnvelope
    {
        public ItemListEnvelope(int _totalCount, IEnumerable<Item> _results)
        {
            this.totalCount = _totalCount;
            this.results = _results;
        }

        public IEnumerable<Item> results { get; set; }
    }
}
