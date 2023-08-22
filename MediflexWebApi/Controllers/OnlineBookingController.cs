using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/onlinebooking/")]
    [ApiController]
    public class OnlineBookingController : RootApiController
    {
        [HttpGet("list")]
        public OnlineBookingListEnvelope ItemList([FromQuery] OnlineBookingListHelper listHelper)  // paging needed
        {
            OnlineBookingListEnvelope envelope = this._btx.GetOnlineBookingManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{recNo}")]
        public OnlineBooking GetByRecNo(int recNo)
        {
            return this._btx.GetOnlineBookingManager().Get(recNo);
        }

        [HttpPost("Create")]
        public void CreateOnlineBooking([FromBody] OnlineBooking onlineBooking)
        {
            this._btx.GetOnlineBookingManager().Create(onlineBooking);
        }
        [HttpPost("Update")]
        public void UpdateOnlineBooking([FromBody] OnlineBooking onlineBooking)
        {
            this._btx.GetOnlineBookingManager().Update(onlineBooking);
        }
        [HttpPost("DeleteOnlineBooking/{recno}/{status}")]
        public void DeleteOnlineBooking(int recno, int status)
        {
            this._btx.GetOnlineBookingManager().DeleteOnlineBooking(recno, status);
        }
        [HttpGet("BillingMonthValidate/{billingMonth}")]
        public OnlineBooking BillingMonthValidate(string BillingMonth)
        {
            return this._btx.GetOnlineBookingManager().BillingMonthValidate(BillingMonth);
        }
        [HttpPost]
        [Route("importOnlineBooking")]
        public OnlineBooking ImportOnlineBooking([FromBody] OnlineBooking smsSummary)
        {
                byte[] bytes = Encoding.ASCII.GetBytes(smsSummary.fileContent.ToString());
                string filePath = "temp/FileBodyForImport.csv";
                System.IO.File.WriteAllBytes(Path.GetFullPath(filePath), bytes);
            return this._btx.GetOnlineBookingManager().ImportOnlineBooking(smsSummary);
           
        }
    }
}
