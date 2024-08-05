using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTeir.BusinessObjects
{
    public class StagingSupportEmailManager : RootManager
    {

        public StagingSupportEmailManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public StagingSupportEmailListEnvelope GetListEnvelope(StagingSupportEmailListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new StagingSupportEmailListHelper();
            }
            return GetStagingSupportEmailRepository().GetListEnvelope(listHelper);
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
        public void Delete(int id)
        {
            GetStagingSupportEmailRepository().Delete(id);
        }
    }
    
}
