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
    public class SupportIssueActivityManager : RootManager
    {
        public SupportIssueActivityManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public SupportIssueActivityListEnvelope GetListEnvelope(SupportIssueActivityListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SupportIssueActivityListHelper();
            }
            return GetSupportIssueActivityRepository().GetListEnvelope(listHelper);
        }

        public Supportissueactivity Get(int recno)
        {
            return GetSupportIssueActivityRepository().Get(recno);
        }
        public void Create(Supportissueactivity supportissueactivity)
        {
            GetSupportIssueActivityRepository().Create(supportissueactivity);
        }

        public void Update(Supportissueactivity supportissueactivity)
        {
            GetSupportIssueActivityRepository().Update(supportissueactivity);
        }
    }
}
