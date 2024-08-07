using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;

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
        public Item Get(int RecNo)
        {
            return GetItemRepository().Get(RecNo);
        }
        public void Create(Item item)
        {
            if (item.RecNo > 0)
            {
                this.Update(item);
                return;
            }
            GetItemRepository().Create(item);
        }
       /* public void Update(Item item)
        {
            GetItemRepository().Update(item);
        }*/

        public void DeleteItem(int RecNo)
        {
            GetItemRepository().DeleteItem(RecNo);
        }
        public void Update(Item item)
        {
            GetItemRepository().Update(item);
        }

        public ItemListEnvelope AllItemList(ItemListHelper listHelper)
        {
          return  GetItemRepository().AllItemList(listHelper);
        }
    }
}
