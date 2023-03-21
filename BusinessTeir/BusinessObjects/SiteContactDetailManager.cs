using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTeir.BusinessObjects
{
    public class SiteContactDetailManager : RootManager
    {
        public SiteContactDetailManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public SiteContactDetailListEnvelope GetListEnvelope(SiteContactDetailListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SiteContactDetailListHelper();
            }
            return GetSiteContactDetailRepository().GetListEnvelope(listHelper);
        }

        public Sitecontactdetail Get(int recno)
        {
            return GetSiteContactDetailRepository().Get(recno);
        }
        public Sitecontactdetail GetSiteId(string siteId)
        {
            return GetSiteContactDetailRepository().GetSiteId(siteId);
        }
        public void Create(Sitecontactdetail contact)
        {
            if (contact.Recno > 0)
            {
                this.Update(contact);
                return;
            }
            GetSiteContactDetailRepository().Create(contact);
        }

        public void Update(Sitecontactdetail contact)
        {
            GetSiteContactDetailRepository().Update(contact);
        }
        public List<Sitecontactdetail> ContactListBySiteId(string siteId)
        {
            return GetSiteContactDetailRepository().GetAllSiteBySiteId(siteId);
        }
        public void ChangeStatus(string siteId, int status)
        {
            using (var dbContextTransaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetSiteContactDetailRepository().ChangeStatus(siteId, status);
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw new Exception("Problem while update contact status.");
                }
            }
        }
        public void ChangeMainContact(string siteId)
        {
            Sitecontactdetail contact = GetSiteContactDetailRepository().GetSiteId(siteId);
            GetSiteContactDetailRepository().UpdateMainContactByCustomerRecNo(contact.SiteId);
            GetSiteContactDetailRepository().UpdateMainContact(siteId);
        }

    }
}
