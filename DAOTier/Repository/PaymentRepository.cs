using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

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
            if (listHelper.ClientRecNo>0 && listHelper.ClientRecNo != null)
            {
                predicate = predicate.And(p => p.ClientRecNo.Equals(listHelper.ClientRecNo));
            }
            //if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            //{
            //    predicate = predicate.And(p => p.SfName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.SfDept.ToLower().Contains(listHelper.QuickSearch.ToLower())
            //    || p.SfEmail.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            //}
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public Payment Get(int recNo)
        {
            return this._ctx.Payments.FirstOrDefault(x => x.RecNo == recNo);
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
        public void Delete(int Recno)
        {
            try
            {
                var payment = this._ctx.Payments.FirstOrDefault(c => c.RecNo == Recno);

                if (payment != null)
                {
                    this._ctx.Payments.Remove(payment);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Payment from DB: " + e.Message, e);
            }
        }
    }
}
