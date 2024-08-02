using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class DocumentfileRepository
    {
        private localdbContext _ctx;

        public DocumentfileRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public DocumentfileListEnvelope GetListEnvelope(DocumentfileListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Documentfile> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);

            return new DocumentfileListEnvelope(totalRecordCount, list);
        }
        public DocumentfileListEnvelope GetAllList(DocumentfileListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Documentfile> list = query.ToList();

            return new DocumentfileListEnvelope(totalRecordCount, list);
        }
        private IQueryable<Documentfile> GetQueryCriterion(DocumentfileListHelper listHelper)
        {
            IQueryable<Documentfile> query = this._ctx.Documentfiles;
            var predicate = PredicateBuilder.True<Documentfile>();
            if (!String.IsNullOrEmpty(listHelper.FileName))
            {
                predicate = predicate.And(p => p.FileName.Equals(listHelper.FileName));
            }
            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.Recno));
            }
            /* if (!String.IsNullOrEmpty(listHelper.QuickSearch))
             {
                 predicate = predicate.And(p => p.FileName.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.CategoryName.ToLower().Contains(listHelper.QuickSearch.ToLower())
                 || p.ClientRecno.Contains(listHelper.QuickSearch.ToLower()));
             }*/
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;

        }
        public Documentfile Get(int Id)
        {

            Documentfile documentfile = this._ctx.Documentfiles.FirstOrDefault(x => x.Recno == Id);

            return documentfile;
        }
        public Documentfile Create(Documentfile documentfile)
        {
            this._ctx.Documentfiles.Add(documentfile);
            this._ctx.SaveChanges();
            return documentfile;
        }
        public void Update(Documentfile documentfile)
        {
            this._ctx.Documentfiles.Update(documentfile);
            this._ctx.SaveChanges();
        }

        /* public DocumentfileListEnvelope GetDropdownList()
         {
             List<Documentfile> list = this._ctx.Documentfiles.Where(x => x.FileName == "Table Name").ToList();
             return new DocumentfileListEnvelope(list.Count, list);
         }
         public DocumentfileListEnvelope GetBudgetTupeList()
         {
             List<Documentfile> list = this._ctx.Documentfiles.Where(x => x.FileName == "SR BUDHRS").ToList();
             return new DocumentfileListEnvelope(list.Count, list);
         }*/
        public void Delete(int Recno)
        {
            try
            {
                var user = this._ctx.Documentfiles.FirstOrDefault(c => c.Recno == Recno);

                if (user != null)
                {
                    this._ctx.Documentfiles.Remove(user);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Documentfile from DB: " + e.Message, e);
            }

        }
    }
}

