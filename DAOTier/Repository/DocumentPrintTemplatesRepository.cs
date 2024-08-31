using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Microsoft.EntityFrameworkCore;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;

namespace DAOTeir.Repository
{
    public class DocumentPrintTemplatesRepository
    {
        private localdbContext _ctx;

        public DocumentPrintTemplatesRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public DocumentPrintTemplatesListEnvelope GetListEnvelope(DocumentPrintTemplatesListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<DocumentPrintTemplate> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new DocumentPrintTemplatesListEnvelope(totalRecordCount, list);
        }

        public List<DocumentPrintTemplate> GetList(DocumentPrintTemplatesListHelper listHelper)
        {
            IQueryable<DocumentPrintTemplate> query = GetQueryCriterion(listHelper);
            return query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
        }
        private IQueryable<DocumentPrintTemplate> GetQueryCriterion(DocumentPrintTemplatesListHelper listHelper)
        {
            IQueryable<DocumentPrintTemplate> query = this._ctx.DocumentPrintTemplates;
            var predicate = PredicateBuilder.True<DocumentPrintTemplate>();

            if (listHelper.RecNo != 0)
            {
                predicate = predicate.And(p => p.RecNo == listHelper.RecNo);
            }
            if (!String.IsNullOrEmpty(listHelper.Name))
            {
                predicate = predicate.And(p => p.Name.Equals(listHelper.Name));
            }
            if (!String.IsNullOrEmpty(listHelper.Type))
            {
                predicate = predicate.And(p => p.Type.Equals(listHelper.Type));
            }
            if (!String.IsNullOrEmpty(listHelper.Description))
            {
                predicate = predicate.And(p => p.Description.Equals(listHelper.Description));
            }
            if (listHelper.Selected == 0)
            {
                predicate = predicate.And(p => p.IsDefault == 1);
            }
            if (listHelper.QuickSearch != null)
            {
                predicate = predicate.And(p => p.RecNo.ToString().ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.Name.Contains(listHelper.QuickSearch) || p.Type.ToLower().Contains(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "RecNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }

        public DocumentPrintTemplate Get(int RecNo)
        {
            DocumentPrintTemplate documentPrintTemplate = this._ctx.DocumentPrintTemplates.AsNoTracking().FirstOrDefault(x => x.RecNo == RecNo);
            return documentPrintTemplate;
        }
        public List<DocumentPrintTemplate> GetTypeList()
        {
            List<DocumentPrintTemplate> list = this._ctx.DocumentPrintTemplates.ToList();
            return list;
        }
        public List<DocumentPrintTemplate> GetList()
        {
            List<DocumentPrintTemplate> list = this._ctx.DocumentPrintTemplates.ToList();
            return list;
        }

        public void Create(DocumentPrintTemplate documentPrintTemplate)
        {
            this._ctx.DocumentPrintTemplates.Add(documentPrintTemplate);
            this._ctx.SaveChanges();
        }

        public void Update(DocumentPrintTemplate documentPrintTemplate)
        {
            this._ctx.DocumentPrintTemplates.Update(documentPrintTemplate);
            this._ctx.SaveChanges();
        }
        public List<DocumentPrintTemplate> GetListByType(string type)
        {
            List<DocumentPrintTemplate> list = this._ctx.DocumentPrintTemplates.Where(x => x.Type.Equals(type)).ToList();
            return list;
        }

        public void UpdateRange(List<DocumentPrintTemplate> documentPrintTemplates)
        {
            this._ctx.DocumentPrintTemplates.UpdateRange(documentPrintTemplates);
            this._ctx.SaveChanges();
        }

        // private static DocumentPrintTemplate cachedCompany;
        public DocumentPrintTemplate getDetails(string name)
        {
            var list = this._ctx.DocumentPrintTemplates
                        .AsEnumerable() // Bring data into memory
                        .FirstOrDefault(x => x.Name == name);
            return list;
        }
    }
}
