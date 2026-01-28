
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TalmanCRMAPI.Controllers;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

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

        [HttpPost]
        [Route("StatusChange/{id}/{status}")]
        public void StatusChange(int id, int status)
        {
            this._btx.GetSpStaffManager().UpdateStatus(id, status);
        }

        [HttpGet]
        [Route("CheckCodeEmail/{code}/{email}")]
        public IActionResult CheckCodeEmail(string code, string email)
        {
            string test = this._btx.GetSpStaffManager().CheckCodeEmail(code, email);
            var serializedResult = JsonConvert.SerializeObject(test);
            return Ok(serializedResult);
        }

        [HttpGet]
        [Route("CheckEmail/{recno}/{email}")]
        public IActionResult CheckEmail(int recno, string email)
        {
            string test = this._btx.GetSpStaffManager().CheckEmail(recno, email);
            var serializedResult = JsonConvert.SerializeObject(test);
            return Ok(serializedResult);
        }

        [HttpPost]
        [Route("ResetStaffPassword/{recno}")]
        public void ResetPassword(int recno)
        {
            this._btx.GetSpStaffManager().ResetPassword(recno);

        }
        [HttpGet("fullList")]
        public StaffListEnvelope FullList([FromQuery] StaffListHelper listHelper)
        {
            StaffListEnvelope envelope = this._btx.GetSpStaffManager().FullList(listHelper);
            return envelope;
        }
        [HttpPost]
        [Route("changePassword/{newPassword}")]
        public void changePassword(string newPassword)
        {
            this._btx.GetSpStaffManager().changePassword(newPassword);
        }
        [HttpPost]
        [Route("SaveLoggedUserImage/")]
        public ErrorMessageException SaveLoggedUserImage([FromBody] Login login)
        {
            return this._btx.GetLoginManager().SaveLoggedUserImage(login);
        }
    }
}

