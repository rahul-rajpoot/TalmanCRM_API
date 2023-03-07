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
    public class SiteChangeLogManager : RootManager
    {
        public SiteChangeLogManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public SiteChangeLogListEnvelope GetListEnvelope(SiteChangeLogListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SiteChangeLogListHelper();
            }
            return GetSiteChangeLogRepository().GetListEnvelope(listHelper);
        }

        public Sitechangelog Get(int recno)
        {
            return GetSiteChangeLogRepository().Get(recno);
        }
        public void Create(Sitechangelog sitechangelog)
        {
            GetSiteChangeLogRepository().Create(sitechangelog);
        }

        public void Update(Sitechangelog sitechangelog)
        {
            GetSiteChangeLogRepository().Update(sitechangelog);
        }
    }
}
