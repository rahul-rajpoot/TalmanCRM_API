using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediflexWebApi.Controllers
{
    [Route("Mediflex23/Api/siteContactDetail/")]
    [ApiController]
    public class SiteContactDetailController : RootApiController
    {
        [HttpGet("list")]
        public SiteContactDetailListEnvelope CustomerList([FromQuery] SiteContactDetailListHelper listHelper)  // paging needed
        {
            SiteContactDetailListEnvelope envelope = this._btx.GetSiteContactDetailManager().GetListEnvelope(listHelper);
            return envelope;
        }

        [HttpGet("{recno}")]
        public Sitecontactdetail GetContactByRecno(int recno)
        {
            return this._btx.GetSiteContactDetailManager().Get(recno);
        }

        [HttpPost]
        [Route("Create")]
        public void Create([FromBody] Sitecontactdetail contact)
        {
            this._btx.GetSiteContactDetailManager().Create(contact);
        }

        [HttpPost]
        [Route("ChangeStatus/{recNo}/{status}")]
        public void ChangeStatus(int recNo, int status)
        {
            this._btx.GetSiteContactDetailManager().ChangeStatus(recNo, status);
        }

        [HttpPost]
        [Route("ChangeMainContact/{recNo}")]
        public void ChangeMainContact(int recNo)
        {
            this._btx.GetSiteContactDetailManager().ChangeMainContact(recNo);
        }

        [HttpGet]
        [Route("ContactListBySiteId/{siteId}")]
        public List<Sitecontactdetail> ContactListBySiteId(string siteId)
        {
            return this._btx.GetSiteContactDetailManager().ContactListBySiteId(siteId);
        }

    }
}
