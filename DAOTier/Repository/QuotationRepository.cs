using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.IdentityModel.Tokens;

namespace DAOTeir.Repository
{
    public class QuotationRepository
    {
        private localdbContext _ctx;

        public QuotationRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public QuotationListEnvelope GetListEnvelope(QuotationListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Quotation> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            foreach (var quatation in list) {
                SpClient? spClient = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno.Equals(quatation.CuRecNo));
                if (spClient != null)
                {
                    quatation.ClientName = spClient.CuName;
                }
                SpStaff? staff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno.Equals(quatation.CreatedBy));
                if (staff != null) {
                    quatation.CreatedByName= staff.SfName;
                }
            }
            return new QuotationListEnvelope(totalRecordCount, list);
        }
        private IQueryable<Quotation> GetQueryCriterion(QuotationListHelper listHelper)
        {
            IQueryable<Quotation> query = this._ctx.Quotations;
            var predicate = PredicateBuilder.True<Quotation>();
            if (listHelper.RecNo>0)
            {
                predicate = predicate.And(p => p.RecNo.Equals(listHelper.RecNo));
            }
            if (listHelper.CuRecNo > 0)
            {
                predicate = predicate.And(p => p.CuRecNo.Equals(listHelper.CuRecNo));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.QuoteNo.ToLower().Contains(listHelper.QuickSearch.ToLower()) 
                || p.Title.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        //public SpInvoice Get(int Id)
        //{

        //    SpInvoice spInvoice = this._ctx.SpInvoices.FirstOrDefault(x => x.InRecno == Id);
            
        //    return spInvoice;
        //}
        //public SpInvoice Create(SpInvoice spInvoice)
        //{
        //    this._ctx.SpInvoices.Add(spInvoice);
        //    this._ctx.SaveChanges();
        //    return spInvoice;
        //}
        //public void Update(SpInvoice spInvoice)
        //{
        //    this._ctx.SpInvoices.Update(spInvoice);
        //    this._ctx.SaveChanges();
        //}
    }
}
