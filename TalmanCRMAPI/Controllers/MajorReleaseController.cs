
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.HPSF;
using System.Text;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/MajorRelease/")]
    [ApiController]
    public class MajorReleaseController : RootApiController
    {
        [HttpGet("list")]
        public MajorReleaseListEnvelope MajorReleasesList([FromQuery] MajorReleaseListHelper listHelper)
        {
            MajorReleaseListEnvelope envelope = this._btx.GetMajorReleaseManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{MrRecno}")]
        public SpMajorRelease GetMajorRelease(int MrRecno)
        {
            return this._btx.GetMajorReleaseManager().Get(MrRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpMajorRelease SaveMajorRelease([FromBody] SpMajorRelease MrRelno)
        {
            this._btx.GetMajorReleaseManager().Create(MrRelno);
            return MrRelno;
        }
        [HttpPost]
        [Route("Update/")]
        public SpMajorRelease UpdateMajorRelease([FromBody] SpMajorRelease MrRecno)
        {
            this._btx.GetMajorReleaseManager().Update(MrRecno);
            return MrRecno;
        }
        [HttpPost]
        [Route("delete/{MrRecno}")]
        public void delete(int MrRecno)
        {
            this._btx.GetMajorReleaseManager().Delete(MrRecno);
        }

        [HttpGet("MajorRelease/list")]
        public List<SpMajorRelease> GetList()
        {
            List<SpMajorRelease> list = this._btx.GetMajorReleaseManager().GetList();
            return list;
        }
        [HttpPost]
        [Route("changeStatusSheduled/{mrRecno}")]
        public void changeStatusSheduled(int mrRecno)
        {
            this._btx.GetMajorReleaseManager().changeStatusSheduled(mrRecno);
        }
        [HttpPost]
        [Route("changeStatusCancelled/{mrRecno}")]
        public void changeStatusCancelled(int mrRecno)
        {
            this._btx.GetMajorReleaseManager().changeStatusCancelled(mrRecno);
        }
        [HttpPost]
        [Route("changeStatusReleased/{mrRecno}")]
        public void changeStatusReleased(int mrRecno)
        {
            this._btx.GetMajorReleaseManager().changeStatusReleased(mrRecno);
        }
        [HttpGet("fullList")]
        public MajorReleaseListEnvelope FullList([FromQuery] MajorReleaseListHelper listHelper)
        {
            MajorReleaseListEnvelope envelope = this._btx.GetMajorReleaseManager().FullList(listHelper);
            return envelope;
        }

        [HttpPut("savetinFile")]
        public IActionResult SaveTileFile([FromBody] dynamic fileRequest)
        {
             string str = fileRequest;
             byte[] byteArray = Encoding.UTF8.GetBytes(str);
             this._btx.GetMajorReleaseManager().SaveTinFile(byteArray, fileRequest);
             return Ok(true);
        }

        //[HttpGet("downloadTinfile")]
        //public MajorReleaseListEnvelope DownloadTinFile()
        //{
        //    MajorReleaseListEnvelope envelope = this._btx.GetMajorReleaseManager().FullList(listHelper);
        //    return envelope;
        //}
    }
}
