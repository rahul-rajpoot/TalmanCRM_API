using DAOTier.Repository;
using EntityModel.Models;
using System;

namespace DAOTeir.Repository
{
    public class RepositoryContext
    {
        protected readonly localdbContext _ctx;

        public RepositoryContext()
        {
            this._ctx = new localdbContext();
        }
        public LoginRepository GetLoginRepository()
        {
            return new LoginRepository(this._ctx);
        }
        //public SmsSummaryRepository GetSmsSummaryRepository()
        //{
        //    return new SmsSummaryRepository(this._ctx);
        //}

    }
}
