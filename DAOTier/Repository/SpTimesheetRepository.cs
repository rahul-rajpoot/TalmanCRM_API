using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class SpTimesheetRepository
    {
        private localdbContext _ctx;

        public SpTimesheetRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public SpTimesheetListEnvelope GetListEnvelope(SpTimesheetListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpTimesheet> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (SpTimesheet spTimesheet in list)
            {
                if (spTimesheet.TsSfrecno != null)
                {
                    SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == spTimesheet.TsSfrecno);
                    spTimesheet.StaffName = spStaff.SfName;
                    SpContact ClientContact = this._ctx.SpContacts.FirstOrDefault(x => x.CtRecno == spTimesheet.TsCuCtrecno);
                    if (ClientContact != null)
                    {
                        spTimesheet.ClientName = ClientContact.CtName;
                    }
                }
                spTimesheet.StartTime = spTimesheet.TsSttime.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsSttime.TimeOfDay.Minutes.ToString("00");
                spTimesheet.EndTime = spTimesheet.TsChgdate.TimeOfDay.Hours.ToString("00") + ":" + spTimesheet.TsChgdate.TimeOfDay.Minutes.ToString("00");
            }
                return new SpTimesheetListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpTimesheet> GetQueryCriterion(SpTimesheetListHelper listHelper)
        {
            IQueryable<SpTimesheet> query = this._ctx.SpTimesheets;
            var predicate = PredicateBuilder.True<SpTimesheet>();
            if (!String.IsNullOrEmpty(listHelper.TsNotes))
            {
                predicate = predicate.And(p => p.TsNotes.Equals(listHelper.TsNotes));
            }
            if (listHelper.TsRecno > 0)
            {
                predicate = predicate.And(p => p.TsRecno.Equals(listHelper.TsRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.TsNotes.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "TsRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;          
        }
        public SpTimesheet Get(int TsRecno)
        {
            SpTimesheet spTimesheet = this._ctx.SpTimesheets.FirstOrDefault(x => x.TsRecno == TsRecno);    
            return spTimesheet;
        }
        public SpTimesheet Create(SpTimesheet spTimesheet)
        {
            this._ctx.SpTimesheets.Add(spTimesheet);
            this._ctx.SaveChanges();
            return spTimesheet;
        }
        public void Update(SpTimesheet spTimesheet)
        {
            this._ctx.SpTimesheets.Update(spTimesheet);
            this._ctx.SaveChanges();
        }
        public List<SpTimesheet> GetListBySrNo(int srNo)
        {
            List<SpTimesheet> spTimesheetList = this._ctx.SpTimesheets.Where(x => x.TsSrrecno == srNo).ToList();
            return spTimesheetList;
        }


        public List<SpTimesheet> GetListByMoNo(int MoRecno)
        {
            List<SpTimesheet> spTimesheetList = this._ctx.SpTimesheets.Where(x => x.TsMorecno == MoRecno).ToList();
            return spTimesheetList;
        }
    }
}
