using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.Exceptions;


namespace DAOTeir.Repository
{
    public class ClientContractAuditLogRepository
    {
        private localdbContext _ctx;

        public ClientContractAuditLogRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public ClientContractAuditLogListEnvelope GetListEnvelope(ClientContractAuditLogListHelper listHelper)

        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<ClientContractAuditLog> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new ClientContractAuditLogListEnvelope(totalRecordCount, list);
        }
        public IQueryable<ClientContractAuditLog> GetQueryCriterion(ClientContractAuditLogListHelper listHelper)
        {
            IQueryable<ClientContractAuditLog> query = this._ctx.ClientContractAuditLogs;
            var predicate = PredicateBuilder.True<ClientContractAuditLog>();

            if (listHelper.RecNo > 0)
            {
                predicate = predicate.And(p => p.RecNo == listHelper.RecNo);
            }
            if (listHelper.RecordNo > 0)
            {
                predicate = predicate.And(p => p.RecordNo == listHelper.RecordNo);
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        
        public ClientContractAuditLog Get(int RecNo)
        {
            return this._ctx.ClientContractAuditLogs.FirstOrDefault(x => x.RecNo == RecNo);
        }
        public void Create(ClientContractAuditLog clientContractAuditLog)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.ClientContractAuditLogs.Add(clientContractAuditLog);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Client Contract Audit Log. Error: {0}", ex.Message));
                }
            }
        }

        public void Update(ClientContractAuditLog clientContractAuditLog)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    this._ctx.ClientContractAuditLogs.Update(clientContractAuditLog);
                    this._ctx.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Client Contract Audit Log. Error: {0}", ex.Message));
                }
            }
        }
        public void DeleteClientContractAuditLog(int RecNo)
        {
            try
            {
                var clientContractAuditLog = this._ctx.ClientContractAuditLogs.FirstOrDefault(c => c.RecNo == RecNo);

                if (clientContractAuditLog != null)
                {
                    this._ctx.ClientContractAuditLogs.Remove(clientContractAuditLog);
                    this._ctx.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception("Problem while deleting Client Contract Audit Log from DB: " + e.Message, e);
            }

        }
    }
}
