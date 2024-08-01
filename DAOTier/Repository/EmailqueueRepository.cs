using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using static System.Net.Mime.MediaTypeNames;

namespace DAOTeir.Repository
{
    public class EmailqueueRepository
    {
        private localdbContext _ctx;

        public EmailqueueRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        public Emailqueue Create(Emailqueue emailqueue)
        {
            this._ctx.Emailqueues.Add(emailqueue);
            this._ctx.SaveChanges();
            return emailqueue;
        }
    }
}
