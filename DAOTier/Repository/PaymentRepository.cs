using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;

namespace DAOTeir.Repository
{
    public class PaymentRepository
    {
        private localdbContext _ctx;

        public PaymentRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public PaymentListEnvelope GetListEnvelope(PaymentListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Payment> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (Payment payment in list) {

                if (payment.ClientRecNo != null) {

                    SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == payment.ClientRecNo);

                    if (client != null) {
                        payment.ClientName = client.CuName;
                    }
                }
            }

            return new PaymentListEnvelope(totalRecordCount, list);
        }
        private IQueryable<Payment> GetQueryCriterion(PaymentListHelper listHelper)
        {
            IQueryable<Payment> query = this._ctx.Payments;
            var predicate = PredicateBuilder.True<Payment>();
            //if (!String.IsNullOrEmpty(listHelper.SfName) && listHelper.SfName!="null")
            //{
            //    predicate = predicate.And(p => p.SfName.Equals(listHelper.SfName));
            //}
            //if (!String.IsNullOrEmpty(listHelper.SfNo) && listHelper.SfNo != "null")
            //{
            //    predicate = predicate.And(p => p.SfNo.Equals(listHelper.SfNo));
            //}
            //if (listHelper.SfRecno > 0)
            //{
            //    predicate = predicate.And(p => p.SfRecno.Equals(listHelper.SfRecno));
            //}
            //if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            //{
            //    predicate = predicate.And(p => p.SfName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SfDept.ToLower().Contains(listHelper.QuickSearch.ToLower())
            //    || p.SfEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            //}
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public Payment Create(Payment payment)
        {
            this._ctx.Payments.Add(payment);
            this._ctx.SaveChanges();
            return payment;
        }
        public void Update(Payment payment)
        {
            this._ctx.Payments.Update(payment);
            this._ctx.SaveChanges();
        }
        public PaymentListEnvelope GetDropdownList()
        {
            List<Payment> list = this._ctx.Payments.ToList();
            return new PaymentListEnvelope(list.Count, list);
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
