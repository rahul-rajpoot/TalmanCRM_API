using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTeir.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using DAOTier.Exceptions;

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
            List<Invoice> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

           /* foreach (Invoice invoice in list)
            {
                List<InvoiceItem> invoiceitem = this._ctx.InvoiceItems.Where(x => x.InvoiceNumber == invoice.InvoiceNumber).ToList();
                invoice.invoiceItemList = invoiceitem;

                SpClient client = this._ctx.SpClients.Where(x => x.CuRecno == invoice.CuRecNo).FirstOrDefault();
                if (client != null)
                {
                    //invoice.namewithsite = client.companyWithSiteId;
                    invoice.creditTo = client.CreditAmount;
                    invoice.leftTo = client.TotalDueAmount;
                }
            }*/
            return new InvoiceListEnvelope(totalRecordCount, list);
        }
        private IQueryable<Invoice> GetQueryCriterion(InvoiceListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<Invoice> query = this._ctx.Invoices;
            var predicate = PredicateBuilder.True<Invoice>();
            if (!String.IsNullOrEmpty(listHelper.InvoiceNumber))
            {
                predicate = predicate.And(p => p.InvoiceNumber.Equals(listHelper.InvoiceNumber));
            }

            if (listHelper.Status != null)
            {
                predicate = predicate.And(p => p.Status.Equals(listHelper.Status));
            }
            if (listHelper.CuRecNo != null && listHelper.CuRecNo>0)
            {
                predicate = predicate.And(p => p.CuRecNo.Equals(listHelper.CuRecNo));
            }
            if (listHelper.invoiceDateFromDate != null && listHelper.invoiceDateEndDate != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.invoiceDateFromDate);
                DateTime endDate = DateTime.Parse(listHelper.invoiceDateEndDate);

                predicate = predicate.And(p => p.InvoiceDate >= fromDate && p.InvoiceDate <= endDate);
            }

            if (listHelper.dueDateFromDate != null && listHelper.dueDateEndDate != null)
            {
                DateTime fromDate = DateTime.Parse(listHelper.dueDateFromDate);
                DateTime endDate = DateTime.Parse(listHelper.dueDateEndDate);

                predicate = predicate.And(p => p.DueDate >= fromDate && p.DueDate <= endDate);
            }


            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.InvoiceNumber.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "InvoiceNumber" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }

        private void SetAdvancedGridFilters(InvoiceListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                filter.value = filter.value == "null" ? null : filter.value;
                switch (filter.property)
                {
                    case "number":
                        if (filter.value != null)
                        {
                            listHelper.InvoiceNumber = filter.value;
                        }
                        break;

                    case "invoiceDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];
                                listHelper.invoiceDateFromDate = startDate;
                                listHelper.invoiceDateEndDate = endDate;
                            }
                        }
                        break;

                    case "dueDate":

                        if (filter.value != null)
                        {
                            string[] dates = filter.value.Split('-');
                            if (dates.Length == 2)
                            {
                                string startDate = dates[0];
                                string endDate = dates[1];
                                listHelper.dueDateFromDate = startDate;
                                listHelper.dueDateEndDate = endDate;
                            }
                        }
                        break;
                    case "status":
                        if (filter.value != null)
                        {
                            listHelper.Status = filter.value == "1" ? 1 : 0;
                        }
                        break;




                    default:
                        break;
                }
            }

        }
        public Invoice Get(string InvoiceNumber)
        {

            Invoice invoice = this._ctx.Invoices.Where(x => x.InvoiceNumber == InvoiceNumber).AsNoTracking().FirstOrDefault();

            return invoice;
        }
        public Invoice Create(Invoice invoice)
        {
            this._ctx.Invoices.Add(invoice);
            this._ctx.SaveChanges();
            return invoice;
        }
        public void Update(Invoice invoice)
        {
            this._ctx.Invoices.Update(invoice);
            this._ctx.SaveChanges();
        }
        public List<Invoice>  (InvoiceListHelper listHelper)
        {
            IQueryable<Invoice> query = GetQueryCriterion(listHelper);
            return query.OrderByDescending(x => x.InvoiceNumber).ToList();
        }
        public List<Invoice> GetInvoiceListByMorecno(int Morecno)
        {
            var query = string.Format("select * from invoice where sr_rec_no in (select sr_recno from spSupportRequests where sr_no in(SELECT ms_srno FROM spModSrLink WHERE ms_mono in(SELECT mo_no FROM spModifications WHERE mo_no like '%{0}')));", Morecno);
            List<Invoice> list = this._ctx.Invoices.FromSqlRaw<Invoice>(query).ToList();
            return list;
        }

        public List<Invoice> GetInvoiceList(InvoiceListHelper listHelper)
        {
            throw new NotImplementedException();
        }
    }
}
