using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediflexWebApi.Utils
{
    public class InnerListData
    {
        private IList _dataRows = new ArrayList();

        public void Add(String[] rowData)
        {
            _dataRows.Add(rowData);
        }

        public IList Get()
        {
            return _dataRows;
        }
    }
}
