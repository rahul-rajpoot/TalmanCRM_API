using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class InvoiceRepository
    {
        private localdbContext _ctx;

        public InvoiceRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public InvoiceListEnvelope GetListEnvelope(InvoiceListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpInvoice> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new InvoiceListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpInvoice> GetQueryCriterion(InvoiceListHelper listHelper)
        {
            IQueryable<SpInvoice> query = this._ctx.SpInvoices;
            var predicate = PredicateBuilder.True<SpInvoice>();
            if (!String.IsNullOrEmpty(listHelper.InNo))
            {
                predicate = predicate.And(p => p.InNo.Equals(listHelper.InNo));
            }
            if (listHelper.InRecno > 0)
            {
                predicate = predicate.And(p => p.InRecno.Equals(listHelper.InRecno));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.InNo.ToLower().Contains(listHelper.QuickSearch.ToLower()) 
                || p.InGendesc.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "InNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpInvoice Get(int Id)
        {

            SpInvoice spInvoice = this._ctx.SpInvoices.FirstOrDefault(x => x.InRecno == Id);
            
            return spInvoice;
        }
        public SpInvoice Create(SpInvoice spInvoice)
        {
            this._ctx.SpInvoices.Add(spInvoice);
            this._ctx.SaveChanges();
            return spInvoice;
        }
        public void Update(SpInvoice spInvoice)
        {
            this._ctx.SpInvoices.Update(spInvoice);
            this._ctx.SaveChanges();
        }
        public List<SpInvoice> GetInvoiceList(InvoiceListHelper listHelper)
        {
            IQueryable<SpInvoice> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.InRecno).ToList();
        }
    }
}
