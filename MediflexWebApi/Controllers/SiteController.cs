using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/site/")]
    [ApiController]
    public class SiteController : RootApiController
    {
        [HttpGet("list")]
        public SiteListEnvelope SiteList([FromQuery] SiteListHelper listHelper)  // paging needed
        {
            SiteListEnvelope envelope = this._btx.GetSiteManager().GetListEnvelope(listHelper);
            //this.sendInvoice.ReadInvoice();
            return envelope;
        }
        [HttpGet("{siteId}")]
        public Site GetSiteByRecno(string siteId)
        {
            return this._btx.GetSiteManager().Get(siteId);
        }
        [HttpPost("CreateSite")]
        public Site CreateSite([FromBody] Site site)
        {
            this._btx.GetSiteManager().Create(site);
            return site;
        }

        [HttpPost("UpdateSite")]
        public void UpdateSite([FromBody] Site site)
        {
            this._btx.GetSiteManager().Update(site);
        }
        [HttpPost("ChangeInActive")]
        public void ChangeInActive([FromBody] Site site)
        {
            this._btx.GetSiteManager().ChangeInActive(site);
        }
        [HttpPost("cancelSubcription")]
        public void CancelSubscription([FromBody] Site site)
        {
            this._btx.GetSiteManager().CancelSubscription(site);
        }
        [HttpPost]
        [Route("ChangeStatus/{siteId}/{status}")]
        public void ChangeStatus(string siteId, int status)
        {
            this._btx.GetSiteManager().ChangeStatus(siteId, status);
        }

        [HttpPost]
        [Route("RevokeMediflexCore/{siteId}")]
        public void RevokeMediflexCore(string siteId)
        {
            this._btx.GetSiteManager().RevokeMediflexCore(siteId);
        }
        [HttpPost]
        [Route("RevokeClinicalExtation/{siteId}")]
        public void RevokeClinicalExtation(string siteId)
        {
            this._btx.GetSiteManager().RevokeClinicalExtation(siteId);
        }

        [HttpPost("ChangeCreateSite")]
        public void ChangeCreateSite([FromBody] Site site)
        {
            this._btx.GetSiteManager().ChangeCreateSite(site);
        }

        [HttpPost("AddLincenses")]
        public void AddLincenses([FromBody] Site site)
        {
            this._btx.GetSiteManager().AddLincenses(site);
        }

        [HttpGet("State/list")]
        public StateListEnvelope StatetList()
        {
            StateListEnvelope envelope = this._btx.GetStateManager().GetDropdownList();
            return envelope;
        }

        [HttpPost("onSaveGrantExtend")]
        public void onSaveGrantExtend([FromBody] Site site)
        {
            this._btx.GetSiteManager().onSaveGrantExtend(site);
        }
    }
}
