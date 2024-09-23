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
           /* if (!String.IsNullOrEmpty(listHelper.CuName))
            {
                predicate = predicate.And(p => p.CuName.Equals(listHelper.CuName));
            }

           
            if (listHelper.StartDate != null && listHelper.EndDate != null)
            {
                DateTime StartDate = listHelper.StartDate == null ? DateTime.Now : DateTime.Parse(listHelper.StartDate);
                DateTime EndDate = listHelper.EndDate == null ? DateTime.Now : DateTime.Parse(listHelper.EndDate);
                predicate = predicate.And(p => p.CuCrdate >= StartDate && p.CuCrdate <= EndDate);
            }*/
           
            /*if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.CuName.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.CuAdd1.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.CuAdd2.StartsWith(listHelper.QuickSearch) || p.CuTown.StartsWith(listHelper.QuickSearch) || p.CuNo.StartsWith(listHelper.QuickSearch));
            }*/
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Id" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public Emailtemplate Get(int id)
        {
            Emailtemplate emailtemplate = this._ctx.Emailtemplates.FirstOrDefault(x => x.Id == id);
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

    }
}
