using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class StaffRepository
    {
        private localdbContext _ctx;

        public StaffRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public StaffListEnvelope GetListEnvelope(StaffListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpStaff> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new StaffListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpStaff> GetQueryCriterion(StaffListHelper listHelper)
        {
            IQueryable<SpStaff> query = this._ctx.SpStaffs;
            var predicate = PredicateBuilder.True<SpStaff>();
            if (!String.IsNullOrEmpty(listHelper.SfName))
            {
                predicate = predicate.And(p => p.SfName.Equals(listHelper.SfName));
            }
            if (listHelper.SfRecno >0)
            {
                predicate = predicate.And(p => p.SfRecno.Equals(listHelper.SfRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.SfName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SfDept.ToLower().Contains(listHelper.QuickSearch.ToLower())
                || p.SfEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "SfRecno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpStaff Get(int sfRecno)
        {

            SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == sfRecno);
            
            return spStaff;
        }
        public SpStaff Create(SpStaff spStaff)
        {
            this._ctx.SpStaffs.Add(spStaff);
            this._ctx.SaveChanges();
            return spStaff;
        }
        public void Update(SpStaff spStaff)
        {
            this._ctx.SpStaffs.Update(spStaff);
            this._ctx.SaveChanges();
        }
        public StaffListEnvelope GetDropdownList()
        {
            List<SpStaff> list = this._ctx.SpStaffs.ToList();
            return new StaffListEnvelope(list.Count, list);
        }
        public void Delete(int sfRecno)
        {
            try
            {
                var staff = this._ctx.SpStaffs.FirstOrDefault(c => c.SfRecno == sfRecno);

                if (staff != null)
                {
                    this._ctx.SpStaffs.Remove(staff);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting contact from DB: " + e.Message, e);
            }

        }  
    }
}
