
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NPOI.HPSF;
using System.Text;
using System.Text.Json.Nodes;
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
        public ErrorMessageException SaveMajorRelease([FromBody] SpMajorRelease MrRelno)
        {
            return this._btx.GetMajorReleaseManager().Create(MrRelno);
             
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
        public IActionResult SaveTileFile([FromBody] FileRequest fileRequest)
        {
            if (fileRequest != null)
            {
                try
                {
                    string jsonString = JsonConvert.SerializeObject(fileRequest, Formatting.Indented);
                    var reqObj = JsonConvert.DeserializeObject<FileRequest>(jsonString);
                    byte[] byteArray = Encoding.UTF8.GetBytes(reqObj.FileContent);
                    this._btx.GetMajorReleaseManager().SaveTinFile(byteArray, reqObj.recNo);
                    return Ok(true);
                }
                catch (Exception)
                {
                    return BadRequest(true);
                }
            }
            return BadRequest(true);
        }

        [HttpGet("downloadTinfile")]
        public IActionResult DownloadTinFile(int recNo)
        {
            if (recNo!=0)
            {
                var result = this._btx.GetMajorReleaseManager().GetTinFile(recNo);
                return Ok(result);
            }
            return BadRequest("Invalid Request");
        }
    }
}
