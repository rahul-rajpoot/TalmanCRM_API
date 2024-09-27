using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;
using static iTextSharp.text.pdf.AcroFields;

namespace DAOTeir.Repository
{
    public class EmailTemplateRepository
    {
        private localdbContext _ctx;

        public EmailTemplateRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public EmailTemplateListEnvelope GetListEnvelope(EmailTemplateListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Emailtemplate> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (var item in list)
            {
                
            }
            return new EmailTemplateListEnvelope(totalRecordCount, list);
        }
        private IQueryable<Emailtemplate> GetQueryCriterion(EmailTemplateListHelper listHelper)
        {
            
            IQueryable<Emailtemplate> query = this._ctx.Emailtemplates;
            var predicate = PredicateBuilder.True<Emailtemplate>();
            if (!String.IsNullOrEmpty(listHelper.Name))
            {
                predicate = predicate.And(p => p.Name.Contains(listHelper.Name));
            }
            if (!String.IsNullOrEmpty(listHelper.TemplateType))
            {
                predicate = predicate.And(p => p.TemplateType.Contains(listHelper.TemplateType));
            }
            if (!String.IsNullOrEmpty(listHelper.Subject))
            {
                predicate = predicate.And(p => p.Subject.Contains(listHelper.Subject));
            }
            if (!String.IsNullOrEmpty(listHelper.Events))
            {
                predicate = predicate.And(p => p.Events.Contains(listHelper.Events));
            }

            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Name.Contains(listHelper.QuickSearch.ToLower()) || p.Name.Contains(listHelper.QuickSearch)
                 || p.TemplateType.Contains(listHelper.QuickSearch.ToLower()) || p.TemplateType.Contains(listHelper.QuickSearch)
                 || p.Subject.Contains(listHelper.QuickSearch.ToLower()) || p.Subject.Contains(listHelper.QuickSearch));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Id" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public Emailtemplate Get(int Id)
        {
            Emailtemplate emailtemplate = this._ctx.Emailtemplates.FirstOrDefault(x => x.Id == Id);
            return emailtemplate;
        }

        public string commaSeperated(List<string> list)
        {
            return string.Join(", ", list);
        }
        public Emailtemplate Create(Emailtemplate emailtemplate)
        {
            this._ctx.Emailtemplates.Add(emailtemplate);
            this._ctx.SaveChanges();
            return emailtemplate;
        }
        public void Update(Emailtemplate emailtemplate)
        {
            this._ctx.Emailtemplates.Update(emailtemplate);
            this._ctx.SaveChanges();
        }

        public void Delete(int id)
        {
            try
            {
                var emailtemplate = this._ctx.Emailtemplates.FirstOrDefault(c => c.Id == id);

                if (emailtemplate != null)
                {
                    this._ctx.Emailtemplates.Remove(emailtemplate);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Client from DB: " + e.Message, e);
            }
        }
        public void onMarkEnableEmailTemplate(int Id)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[Emailtemplate] SET is_enable ='{1}' WHERE id = {0}", Id, 1);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while updating status in DB: " + e.StackTrace);
                }
            }
        }
        public void onMarkDisabledEmailTemplate(int Id)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[Emailtemplate] SET is_enable ='{1}' WHERE id = {0}", Id, 0);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while updating status in DB: " + e.StackTrace);
                }
            }
        }
        public void onMarkDefaultEmailTemplate(int Id)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = string.Format("UPDATE [dbo].[Emailtemplate] SET is_default ='{1}' WHERE id = {0}", Id, 1);
                    this._ctx.Database.ExecuteSqlRaw(query);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while updating status in DB: " + e.StackTrace);
                }
            }
        }       
    }
}
