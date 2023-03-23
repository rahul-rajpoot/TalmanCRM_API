using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/item/")]
    [ApiController]
    public class ItemController : RootApiController
    {
        [HttpGet("list")]
        public ItemListEnvelope ItemList([FromQuery] ItemListHelper listHelper)  // paging needed
        {
            ItemListEnvelope envelope = this._btx.GetItemManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{recNo}")]
        public Item GetItemByRecno(int recNo)
        {
            return this._btx.GetItemManager().Get(recNo);
        }

        [HttpPost("Create")]
        public void CreateItem([FromBody] Item item)
        {
            this._btx.GetItemManager().Create(item);
        }
        [HttpPost("DeleteItem/{recno}")]
        public void DeleteItem(int recno)
        {
            this._btx.GetItemManager().DeleteItem(recno);
        }
    }
}
