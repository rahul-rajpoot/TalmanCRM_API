using BusinessTeir.Framework.Utils;
using EntityModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTeir.BusinessObjects
{
    public class StagingEmailManager : RootManager
    {

        public StagingEmailManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public void SaveData(StagingSupportEmail stagingSupportEmail)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    GetStagingSupportEmailRepository().Create(stagingSupportEmail);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while saving emails to DB: " + ex.StackTrace);
                }
            }
        }
    }
}
