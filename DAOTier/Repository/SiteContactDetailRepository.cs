using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;

namespace DAOTier.Repository
{
    public class SiteContactDetailRepository
    {
        private localdbContext _ctx;

        public SiteContactDetailRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public SiteContactDetailListEnvelope GetListEnvelope(SiteContactDetailListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Sitecontactdetail> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new SiteContactDetailListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Sitecontactdetail> GetQueryCriterion(SiteContactDetailListHelper listHelper)
        {
            IQueryable<Sitecontactdetail> query = this._ctx.Sitecontactdetails;
            var predicate = PredicateBuilder.True<Sitecontactdetail>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Contains(listHelper.SiteId));
            }

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Sitecontactdetail Get(int recNo)
        {
            return this._ctx.Sitecontactdetails.FirstOrDefault(x => x.Recno == recNo);
        }

        public Sitecontactdetail GetSiteId(string siteId)
        {
            return this._ctx.Sitecontactdetails.FirstOrDefault(x => x.SiteId == siteId);
        }

        public void Create(Sitecontactdetail contact)

        {
            Sitecontactdetail sitecontactdetail = this._ctx.Sitecontactdetails.FirstOrDefault(x => x.SiteId.Equals(contact.SiteId));
            if (sitecontactdetail == null)
            {
                contact.Isprimarycontact = true;
            }
            
            Sitecontactdetail Sitecontactdetail_dbInstance = this._ctx.Sitecontactdetails.FirstOrDefault(x => x.Recno.Equals(contact.Recno));
            if (Sitecontactdetail_dbInstance != null)
            {
                throw new Exception("Problem while creating Site contact details");
            }
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    if (Sitecontactdetail_dbInstance == null)
                    {
                        this._ctx.Sitecontactdetails.Add(contact);
                    }
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Site. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(Sitecontactdetail contact)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.Sitecontactdetails.Update(contact);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Site contact detail. Error: {0}", ex.Message));
                }
            }
        }
        public List<Sitecontactdetail> GetAllSiteBySiteId(string siteId)
        {
            var list = this._ctx.Sitecontactdetails.FromSqlRaw<Sitecontactdetail>(String.Format("SELECT * FROM sitecontactdetail where site_id='{0}' order by recNo desc", siteId));
            return list.ToList();
        }
        public void ChangeStatus(string siteId, int status)
        {
            string query = String.Format("UPDATE sitecontactdetail SET status={1} WHERE site_id='{0}'", siteId, status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
        public void UpdateMainContactByCustomerRecNo(string siteId)
        {
            this._ctx.Database.ExecuteSqlRaw(String.Format("UPDATE sitecontactdetail SET isprimarycontact=false WHERE site_id='{0}'", siteId));
            this._ctx.SaveChanges();
        }

        public void UpdateMainContact(int recno)
        {
            this._ctx.Database.ExecuteSqlRaw(String.Format("UPDATE sitecontactdetail SET isprimarycontact=true WHERE recno='{0}'", recno));
            this._ctx.SaveChanges();
        }
    }
}
