using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class ModSrLinkRepository
    {
        private localdbContext _ctx;

        public ModSrLinkRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public ModSrLinkListEnvelope GetListEnvelope(ModSrLinkListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<SpModSrLink> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
           
            return new ModSrLinkListEnvelope(totalRecordCount, list);
        }
        private IQueryable<SpModSrLink> GetQueryCriterion(ModSrLinkListHelper listHelper)
        {
            IQueryable<SpModSrLink> query = this._ctx.SpModSrLinks;
            var predicate = PredicateBuilder.True<SpModSrLink>();
            if (!String.IsNullOrEmpty(listHelper.MsMono))
            {
                predicate = predicate.And(p => p.MsMono.Equals(listHelper.MsMono));
            }
            if (!String.IsNullOrEmpty(listHelper.MsSrno))
            {
                predicate = predicate.And(p => p.MsSrno.Equals(listHelper.MsSrno));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "MsUpdate" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
            
        }
        public SpModSrLink Get(int msRecno)
        {

            SpModSrLink modSrlink = this._ctx.SpModSrLinks.FirstOrDefault(x => x.MsRecno == msRecno);
            
            return modSrlink;
        }
        public SpModSrLink Create(SpModSrLink spModSrLink)
        {
            this._ctx.SpModSrLinks.Add(spModSrLink);
            this._ctx.SaveChanges();
            return spModSrLink;
        }
        public void Update(SpModSrLink spModSrLink)
        {
            this._ctx.SpModSrLinks.Update(spModSrLink);
            this._ctx.SaveChanges();
        }
        public void Delete(SpModSrLink spModSrLink)
        {
            this._ctx.SpModSrLinks.Remove(spModSrLink);
            this._ctx.SaveChanges();
        }
        public List<SpModSrLink> GetListBySrNo(string srNo)
        {
            List<SpModSrLink> spModSrLinkList = this._ctx.SpModSrLinks.Where(x => x.MsSrno == srNo).ToList();
            return spModSrLinkList;
        }
        public List<SpModSrLink> GetListByMoNo(string Mono)
        {
            List<SpModSrLink> spModSrLinkList = this._ctx.SpModSrLinks.Where(x => x.MsMono == Mono).ToList();
            return spModSrLinkList;
        }
    }
}
