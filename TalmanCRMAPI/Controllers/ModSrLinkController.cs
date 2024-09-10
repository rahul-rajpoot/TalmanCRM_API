
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;
using TalmanCRMAPI.Controllers;

namespace TalmanCRMAPI.Controllers
{
    [Route("TalmanCrm24/Api/ModSrLink/")]
    [ApiController]
    public class ModSrLinkController : RootApiController
    {                
        [HttpGet("list")]
        public ModSrLinkListEnvelope ModSrLinkList([FromQuery] ModSrLinkListHelper listHelper)
        {
            ModSrLinkListEnvelope envelope = this._btx.GetModSrLinkManager().GetListEnvelope(listHelper);
            return envelope;
        }
        [HttpGet("{msRecno}")]
        public SpModSrLink Getuser(int msRecno)
        {
            return this._btx.GetModSrLinkManager().Get(msRecno);
        }
        [HttpPost]
        [Route("Create/")]
        public SpModSrLink SaveUser([FromBody] SpModSrLink spModSrLink)
        {
            this._btx.GetModSrLinkManager().Create(spModSrLink);
            return spModSrLink;
        }
        [HttpPost]
        [Route("Update/")]
        public SpModSrLink UpdateUser([FromBody] SpModSrLink spModSrLink)
        {
            this._btx.GetModSrLinkManager().Update(spModSrLink);
            return spModSrLink;
        }
       
        [HttpGet("GetSRModLinkbySrNo/{srNo}")]
        public List<SpModSrLink> GetSRModLinkbySrNo(string srNo)
        {
            return this._btx.GetModSrLinkManager().GetSRModLinkbySrNo(srNo);
        }
        [HttpGet("GetSRModLinkbyMono/{Mono}")]
        public List<SpModSrLink> GetSRModLinkbyMono(string Mono)
        {
            return this._btx.GetModSrLinkManager().GetSRModLinkbyMono(Mono);
        }

        [HttpPost]
        [Route("linkSRToModification/{SrNo}/{MoNo}")]
        public SpModSrLink linkSRToModification(string SrNo, string MoNo)
        {
            return this._btx.GetModSrLinkManager().linkSRToModification(SrNo, MoNo); 
        }

        [HttpPost]
        [Route("delete/{recno}")]
        public void delete(int recno)
        {
            this._btx.GetModSrLinkManager().Delete(recno);
        }

    }
}

