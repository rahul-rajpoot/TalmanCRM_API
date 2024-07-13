
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/Staff/")]
    [ApiController]
    public class StaffController : RootApiController
    {                
        [HttpGet("list")]
        public StaffListEnvelope StaffsList([FromQuery] StaffListHelper listHelper)
        {
            StaffListEnvelope envelope = this._btx.GetSpStaffManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{sfRecno}")]
        public SpStaff GetStaff(int SfRecno)
        {
            return this._btx.GetSpStaffManager().Get(SfRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpStaff SaveStaff([FromBody] SpStaff spStaff)
        {
            this._btx.GetSpStaffManager().Create(spStaff);
            return spStaff;
        }
        [HttpPost]
        [Route("Update/")]
        public SpStaff UpdateStaff([FromBody] SpStaff spStaff)
        {
            this._btx.GetSpStaffManager().Update(spStaff);
            return spStaff;
        }
        [HttpPost]
        [Route("DeleteStaff/{id}")]
        public void deleteStaff(int id)
        {
            this._btx.GetSpStaffManager().Delete(id);
        }
        [HttpGet("Staff/list")]
        public StaffListEnvelope ReasonList()
        {
            StaffListEnvelope envelope = this._btx.GetSpStaffManager().GetDropdownList();
            return envelope;
        }
    }
}

