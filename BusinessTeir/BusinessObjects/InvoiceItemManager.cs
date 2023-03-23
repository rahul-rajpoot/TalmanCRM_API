using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTeir.BusinessObjects
{
    public class InvoiceItemManager : RootManager
    {
        public InvoiceItemManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public InvoiceItemListEnvelope GetListEnvelope(InvoiceItemListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new InvoiceItemListHelper();
            }
            return GetInvoiceItemRepository().GetListEnvelope(listHelper);
        }

        public Invoiceitem Get(int recno)
        {
            return GetInvoiceItemRepository().Get(recno);
        }
        public void Create(Invoiceitem invoiceitem)
        {
            GetInvoiceItemRepository().Create(invoiceitem);
        }

        public void Update(Invoiceitem invoiceitem)
        {
            GetInvoiceItemRepository().Update(invoiceitem);
        }

        public InvoiceItemListEnvelope GetInvoiceItemList()
        {
            return GetInvoiceItemRepository().GetInvoiceItemList();
        }
    }
}
