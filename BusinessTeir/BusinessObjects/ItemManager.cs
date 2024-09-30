using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using static System.Net.Mime.MediaTypeNames;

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
        public ErrorMessageException Create(Item item)
        {
            ErrorMessageException response = new ErrorMessageException();

            if (item.RecNo > 0)
            {
                var itemCode1 = GetItemRepository().GetByCodeFilter(item.Code);
                if (itemCode1 == null)
                {

                    this.Update(item);
                    return response;
                }
                else
                {
                    response.errorMsg = "Item Code " + item.Code + "  is Already Exists. ";
                }
            }
            var itemCode = GetItemRepository().GetByCodeFilter(item.Code);
            if (itemCode == null)
            {
                item.Status = 1;
                GetItemRepository().Create(item);
            }
            else
            {
                response.errorMsg = "Item Code " + item.Code + "  is Already Exists. ";
            }

            return response;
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
        public void onMarkAvailableItems(int RecNo)
        {
            GetItemRepository().onMarkAvailableItems(RecNo);
        }
        public void onMarkUnavailableItems(int RecNo)
        {
            GetItemRepository().onMarkUnavailableItems(RecNo);
        }
    }
}
