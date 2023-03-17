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
    public class ItemManager : RootManager
    {
        public ItemManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public ItemListEnvelope GetListEnvelope(ItemListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new ItemListHelper();
            }
            return GetItemRepository().GetListEnvelope(listHelper);
        }
        public Item Get(int recno)
        {
            return GetItemRepository().Get(recno);
        }
        public void Create(Item item)
        {
            if (item.Recno > 0)
            {
                this.Update(item);
                return;
            }
            GetItemRepository().Create(item);
        }
        public void Update(Item item)
        {
            GetItemRepository().Update(item);
        }

        public void DeleteItem(int recno)
        {
            GetItemRepository().DeleteItem(recno);
        }
    }
}
