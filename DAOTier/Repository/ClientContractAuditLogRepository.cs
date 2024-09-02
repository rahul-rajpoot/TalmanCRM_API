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
             this._ctx.ClientContractAuditLogs.Add(clientContractAuditLog);
             this._ctx.SaveChanges();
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
        public ClientContractAuditLogListEnvelope GetListByActionEnvelope(ClientContractAuditLogListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<ClientContractAuditLog> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            foreach (ClientContractAuditLog item in list)
            {
                item.ActionList = new List<AuditLog>();
                if (item.NewFee != null)
                {
                    item.ActionList.Add(this.makeRecord(item));
                }
                if (item.NewAnniversaryMonth != null)
                {
                    item.ActionList.Add(this.makeRecord(item)); ;
                }
                if (item.NewInvoicePrequency != null)
                {
                    item.ActionList.Add(this.makeRecord(item));
                }
                if (item.NewLicencedDbs != null)
                {
                    item.ActionList.Add(this.makeRecord(item));
                }
                if (item.NewLicencedDbsFee != null)
                {
                    item.ActionList.Add(this.makeRecord(item));
                }
                if (item.NewLicencedUsers != null)
                {
                    item.ActionList.Add(this.makeRecord(item));
                }
                if (item.NewSupportIncluded != null)
                {
                    item.ActionList.Add(this.makeRecord(item));
                }
            }
            return new ClientContractAuditLogListEnvelope(totalRecordCount, list);
        }
        private AuditLog makeRecord(ClientContractAuditLog clientContractAuditLog)
        {
            AuditLog record = new AuditLog();
            if (clientContractAuditLog.NewFee != null)
            {
                record.Action = clientContractAuditLog.Actions;
                record.Id = clientContractAuditLog.RecNo;
                record.Entity = clientContractAuditLog.Entity;
                record.NewFee = clientContractAuditLog.NewFee;
                record.PrevFee = clientContractAuditLog.PrevFee;
            }
            if (clientContractAuditLog.NewAnniversaryMonth != null)
            {
                record.Action = clientContractAuditLog.Actions;
                record.Id = clientContractAuditLog.RecNo;
                record.Entity = clientContractAuditLog.Entity;
                record.NewAnniversaryMonth=clientContractAuditLog.NewAnniversaryMonth;
                record.PrevAnniversaryMonth = clientContractAuditLog.PrevAnniversaryMonth;
            }
            if (clientContractAuditLog.NewInvoicePrequency != null)
            {
                record.Action = clientContractAuditLog.Actions;
                record.Id = clientContractAuditLog.RecNo;
                record.Entity = clientContractAuditLog.Entity;
                record.NewInvoicePrequency=clientContractAuditLog.NewInvoicePrequency;
                record.PrevInvoicePrequency = clientContractAuditLog.PrevInvoicePrequency;
            }
            if (clientContractAuditLog.NewLicencedDbs != null)
            {
                record.Action = clientContractAuditLog.Actions;
                record.Id = clientContractAuditLog.RecNo;
                record.Entity = clientContractAuditLog.Entity;
                record.NewLicencedDbs=clientContractAuditLog.NewLicencedDbs;
                record.PrevLicencedDbs= clientContractAuditLog.PrevLicencedDbs;
            }
            if (clientContractAuditLog.NewLicencedDbsFee != null)
            {
                record.Action = clientContractAuditLog.Actions;
                record.Id = clientContractAuditLog.RecNo;
                record.Entity = clientContractAuditLog.Entity;
                record.NewLicencedDbsFee = clientContractAuditLog.NewLicencedDbsFee;
                record.PrevLicencedDbsFee = clientContractAuditLog.PrevLicencedDbsFee;
            }
            if (clientContractAuditLog.NewLicencedUsers != null)
            {
                record.Action = clientContractAuditLog.Actions;
                record.Id = clientContractAuditLog.RecNo;
                record.Entity = clientContractAuditLog.Entity;
                record.NewLicencedUsers = clientContractAuditLog.NewLicencedUsers;
                record.PrevLicencedUsers = clientContractAuditLog.PrevLicencedUsers;
            }
            if (clientContractAuditLog.NewSupportIncluded != null)
            {
                record.Action = clientContractAuditLog.Actions;
                record.Id = clientContractAuditLog.RecNo;
                record.Entity = clientContractAuditLog.Entity;
                record.NewSupportIncluded = clientContractAuditLog.NewSupportIncluded;
                record.PrevSupportIncluded = clientContractAuditLog.PrevSupportIncluded;
            }
            return record;
        }
    }
}
