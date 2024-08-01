using EntityModel.Models;
namespace DAOTeir.Repository
{
    public class QuoteAuditLogRepository
    {
        private localdbContext _ctx;

        public QuoteAuditLogRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public QuoteAuditLog Create(QuoteAuditLog quoteAuditLog)
        {
            this._ctx.QuoteAuditLogs.Add(quoteAuditLog);
            this._ctx.SaveChanges();
            return quoteAuditLog;
        }
        public QuoteAuditLog Update(QuoteAuditLog quoteAuditLog)
        {
            this._ctx.QuoteAuditLogs.Update(quoteAuditLog);
            this._ctx.SaveChanges();
            return quoteAuditLog;
        }
        public void CreateQuoteAuditLog(QuoteAuditLog quoteAuditLog)
        {
            this._ctx.QuoteAuditLogs.Add(quoteAuditLog);
            this._ctx.SaveChanges();
        }
        public List<QuoteAuditLog> GetListByQuoteRecNo(int quoteRecNo)
        {
            List<QuoteAuditLog> quoteAuditLogs = this._ctx.QuoteAuditLogs.Where(x => x.QuoteRecNo == quoteRecNo).OrderByDescending(x => x.RecNo).ToList();
            return quoteAuditLogs;
        }


    }
}
