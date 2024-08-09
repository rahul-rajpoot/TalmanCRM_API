using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class SupportRequestsRepository
    {
        private localdbContext _ctx;

        public SupportRequestsRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SupportRequestsListEnvelope GetListEnvelope(SupportRequestsListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSupportRequest> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           foreach( var item in list)
           {
                SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.SrCurecno));
                if (spClient != null)
                {
                    item.clientCuNo = spClient.CuName;
                }
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x=>x.SfRecno.Equals(item.SrAsgsfrn));
                if (spStaff != null)
                {
                    item.loggedBy = spStaff.SfName;
                }
                SpStaff spStaffTo = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.SrLogsfrn));
                if (spStaffTo != null)
                {
                    item.assingTo = spStaffTo.SfName;
                }
                SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjRecno.Equals(item.SrPjrecno));
                if (spProject != null)
                {
                    item.project = spProject.PjNo;
                }
                if (!String.IsNullOrEmpty(item.SrQuotno))
                {
                   item.SrQuotno =null;
                }
                if (!String.IsNullOrEmpty(item.SrInvno))
                {
                    item.SrInvno = null;
                }
                if (!String.IsNullOrEmpty(item.SrCatg))
                {
                    item.SrCatg = null;
                }
            }
            return new SupportRequestsListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpSupportRequest> GetQueryCriterion(SupportRequestsListHelper listHelper)
        {
            IQueryable<SpSupportRequest> query = this._ctx.SpSupportRequests;
            var predicate = PredicateBuilder.True<SpSupportRequest>();
            if (!String.IsNullOrEmpty(listHelper.SrContact))
            {
                predicate = predicate.And(p => p.SrContact.Equals(listHelper.SrContact));
            }
            if (!String.IsNullOrEmpty(listHelper.SrNo)&& listHelper.SrNo!="undefined")
            {
                predicate = predicate.And(p => p.SrNo.Equals(listHelper.SrNo));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SrRecno.ToString().Contains(listHelper.QuickSearch) || p.SrContact.Contains(listHelper.QuickSearch)
                || p.SrDetdesc.Contains(listHelper.QuickSearch));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "srIndate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpSupportRequest Get(string? Id)
        {
            SpSupportRequest spSupportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrNo == Id);
            return spSupportRequest;
        }
        public SpSupportRequest GetbySrRecno(int? srRecno)
        {
            SpSupportRequest spSupportRequest = this._ctx.SpSupportRequests.FirstOrDefault(x => x.SrRecno == srRecno);
            return spSupportRequest;
        }
        public SpSupportRequest Create(SpSupportRequest spSupportRequest)
        {
            this._ctx.SpSupportRequests.Add(spSupportRequest);
            this._ctx.SaveChanges();
            return spSupportRequest;
        }
        public SpSupportRequest Update(SpSupportRequest spSupportRequest)
        {
            this._ctx.SpSupportRequests.Update(spSupportRequest);
            this._ctx.SaveChanges();
            return spSupportRequest;
        }
        public List<SpSupportRequest> GetAllList()
        {
            List<SpSupportRequest> GetAllList = this._ctx.SpSupportRequests.ToList();
            return GetAllList;
        }


        public SupportRequestsListEnvelope GetAllList(SupportRequestsListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpSupportRequest> list = query.ToList();
            foreach (var item in list)
            {
                SpClient spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(item.SrCurecno));
                if (spClient != null)
                {
                    item.clientCuNo = spClient.CuName;
                }
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.SrAsgsfrn));
                if (spStaff != null)
                {
                    item.loggedBy = spStaff.SfName;
                }
                SpStaff spStaffTo = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(item.SrLogsfrn));
                if (spStaffTo != null)
                {
                    item.assingTo = spStaffTo.SfName;
                }
                SpProject spProject = this._ctx.SpProjects.FirstOrDefault(x => x.PjRecno.Equals(item.SrPjrecno));
                if (spProject != null)
                {
                    item.project = spProject.PjNo;
                }
                if (!String.IsNullOrEmpty(item.SrQuotno))
                {
                    item.SrQuotno = null;
                }
                if (!String.IsNullOrEmpty(item.SrInvno))
                {
                    item.SrInvno = null;
                }
                if (!String.IsNullOrEmpty(item.SrCatg))
                {
                    item.SrCatg = null;
                }
            }
            return new SupportRequestsListEnvelope(totalRecordCount, list);
        }
    }
}
