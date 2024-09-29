using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/SoftwareMaster/")]
    [ApiController]
    public class SoftwareMasterController : RootApiController
    {
        [HttpGet("list")]
        public SoftwareMasterListEnvelope SoftwareMasterList([FromQuery] SoftwareMasterListHelper listHelper)
        {
            SoftwareMasterListEnvelope envelope = this._btx.GetSoftwareMasterManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("masterList")]
        public List<SpSoftwareMaster> GetSoftwareMasterList()
        {
            var data = this._btx.GetSoftwareMasterManager().GetSoftwareMasterList();
            return data;
        }
        [HttpGet("{RsRecno}")]
        public SpSoftwareMaster GetSoftwareMaster(int RsRecno)
        {
            return this._btx.GetSoftwareMasterManager().Get(RsRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpSoftwareMaster SaveSoftwareMaster([FromBody] SpSoftwareMaster spSoftwareMaster)
        {
            this._btx.GetSoftwareMasterManager().Create(spSoftwareMaster);
            return spSoftwareMaster;
        }
        [HttpPost]
        [Route("Update/")]
        public SpSoftwareMaster UpdateSoftwareMaster([FromBody] SpSoftwareMaster SmRecno)
        {
            this._btx.GetSoftwareMasterManager().Update(SmRecno);
            return SmRecno;
        }

        /*[HttpPost]
        [Route("deleteCargo/{id}")]
        public void deleteCargo(Guid id)
        {
            this._btx.GetSupportRequestsManager().Delete(id);
        }*/

        [HttpPost]
        [Route("delete/{smRecno}")]
        public void delete(int smRecno)
        {
            this._btx.GetSoftwareMasterManager().Delete(smRecno);
        }

        [HttpGet("Application/list")]
        public ApplicationListEnvelope ApplicationList()
        {
            ApplicationListEnvelope envelope = this._btx.GetApplicationManager().GetDropdownList();
            return envelope;
        }

        [HttpGet("Staff/list")]
        public StaffListEnvelope StaffList()
        {
            StaffListEnvelope envelope = this._btx.GetSpStaffManager().GetDropdownList();
            return envelope;
        }

        [HttpGet("Major/list")]
        public MajorReleaseListEnvelope MajorReleaseList()
        {
            MajorReleaseListEnvelope envelope = this._btx.GetMajorReleaseManager().GetDropdownList();
            return envelope;
        }
        [HttpGet("LinkedSoft1/list")]
        public List<SpSoftwareMaster> LinkedSoft1()
        {
            List<SpSoftwareMaster> envelope = this._btx.GetSoftwareMasterManager().LinkedSoft1();
            return envelope;
        }
        [HttpGet("programListByrelease")]
        public List<SpSoftwareMaster> GetprogramList(int releaseNo)
        {
            List<SpSoftwareMaster> list = this._btx.GetSoftwareMasterManager().GetprogramList(releaseNo);
            return list;
        }

        [HttpGet("programList")]
        public SoftwareMasterListEnvelope SoftwareMasterListForProgram([FromQuery] SoftwareMasterListHelper listHelper)
        {
            SoftwareMasterListEnvelope envelope = this._btx.GetSoftwareMasterManager().programList(listHelper);
            return envelope;
        }
        [HttpPost]
        [Route("saveExcludeModifications/")]
        public SpSoftwareMaster saveExcludeModifications([FromBody] SpSoftwareMaster spSoftwareMaster)
        {
            this._btx.GetSoftwareMasterManager().saveExcludeModifications(spSoftwareMaster);
            return spSoftwareMaster;
        }
        [Route("MarkActive/{SmRecno}")]
        public void onActive(int SmRecno)
        {
            this._btx.GetSoftwareMasterManager().onActive(SmRecno);
        }
        [Route("MarkInActive/{SmRecno}")]
        public void onInactive(int SmRecno)
        {
            this._btx.GetSoftwareMasterManager().onInactive(SmRecno);
        }
    }
}

