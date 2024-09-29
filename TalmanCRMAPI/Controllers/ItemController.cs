
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Item/")]
    [ApiController]
    public class ItemController : RootApiController
    {
        [HttpGet("list")]
        public ItemListEnvelope ItemList([FromQuery] ItemListHelper listHelper) 
        {
            ItemListEnvelope envelope = this._btx.GetItemManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("Alllist")]
        public  ItemListEnvelope AllItemList([FromQuery] ItemListHelper listHelper)
        {
            ItemListEnvelope envelope = this._btx.GetItemManager().AllItemList(listHelper);
            return envelope;
        }
        [HttpGet("{RecNo}")]
        public Item GetItemByRecno(int RecNo)
        {
            return this._btx.GetItemManager().Get(RecNo);
        }

        [HttpPost("Create")]
        public ErrorMessageException CreateItem([FromBody] Item item)
        {
            return this._btx.GetItemManager().Create(item);
        }
        [HttpPost("Update/")]
        public Item UpdateItem([FromBody] Item item)
        {
            this._btx.GetItemManager().Update(item);
            return item;
        }
        [HttpPost("DeleteItem/{id}")]
        public void DeleteItem(int id)
        {
            this._btx.GetItemManager().DeleteItem(id);
        }
        [Route("MarkAvailable/{RecNo}")]
        public void onMarkAvailableItems(int RecNo)
        {
            this._btx.GetItemManager().onMarkAvailableItems(RecNo);
        }
        [Route("MarkUnavailable/{RecNo}")]
        public void onMarkUnavailableItems(int RecNo)
        {
            this._btx.GetItemManager().onMarkUnavailableItems(RecNo);
        }
    }
}

