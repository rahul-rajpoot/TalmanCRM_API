using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAOTier.Repository
{
    public class StagingSupportEmailRepository
    {
        private localdbContext _ctx;
        public StagingSupportEmailRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }



        public StagingSupportEmail Create(StagingSupportEmail stagingSupportEmail)
        {
            this._ctx.StagingSupportEmails.Add(stagingSupportEmail);
            this._ctx.SaveChanges();
            return stagingSupportEmail;
        }
    }
}
