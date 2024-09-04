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
            foreach (var item in list)
            {
                SpContract contract = this._ctx.SpContracts.FirstOrDefault(x => x.CoCurecno == (int?)item.RecordNo);
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == (int?)item.ActionBy);
                if (spStaff != null)
                {
                    item.ActionByName = spStaff.SfName;
                }
                if (contract != null)
                {

                    SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == (int?)contract.CoCurecno);
                    if (spStaff != null)
                    {
                        item.ClientName = client.CuName;
                    }
                }
            }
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
                SpContract contract = this._ctx.SpContracts.FirstOrDefault(x => x.CoCurecno == (int?)item.RecordNo);
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == (int?)item.ActionBy);
                if (spStaff != null)
                {
                    item.ActionByName = spStaff.SfName;
                }
                if (contract != null)
                {

                    SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == (int?)contract.CoCurecno);
                    if (spStaff != null)
                    {
                        item.ClientName = client.CuName;
                    }
                }
                item.ActionList = new List<AuditLog>();
                if (item.NewFee != null)
                {
                    item.ActionList.Add(this.makeRecord(item,"Fee"));
                }
                if (item.NewAnniversaryMonth != null)
                {
                    item.ActionList.Add(this.makeRecord(item, "AnniversaryMonth")); ;
                }
                if (item.NewInvoicePrequency != null)
                {
                    item.ActionList.Add(this.makeRecord(item, "InvoicePrequency"));
                }
                if (item.NewLicencedDbs != null)
                {
                    item.ActionList.Add(this.makeRecord(item, "LicencedDbs"));
                }
                if (item.NewLicencedDbsFee != null)
                {
                    item.ActionList.Add(this.makeRecord(item, "LicencedDbsFee"));
                }
                if (item.NewLicencedUsers != null)
                {
                    item.ActionList.Add(this.makeRecord(item, "LicencedUsers"));
                }
                if (item.NewSupportIncluded != null)
                {
                    item.ActionList.Add(this.makeRecord(item, "SupportIncluded"));
                }
            }
            return new ClientContractAuditLogListEnvelope(totalRecordCount, list);
        }
        public AuditLog makeRecord(ClientContractAuditLog clientContractAuditLog, string action)
        {
            SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == clientContractAuditLog.ActionBy);
            AuditLog record = new AuditLog();
            if (action == "Fee")
            {
                record.Action = action;
                record.NewValue = "$"+ clientContractAuditLog.NewFee;
                record.PrevValue = "$" + clientContractAuditLog.PrevFee;
                record.Entity = clientContractAuditLog.Entity;
                if (spStaff != null)
                {
                    record.ActionBy = spStaff.SfName;
                }
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "AnniversaryMonth")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewAnniversaryMonth;
                record.PrevValue = clientContractAuditLog.PrevAnniversaryMonth;
                record.Entity= clientContractAuditLog.Entity;
                if (spStaff != null)
                {
                    record.ActionBy = spStaff.SfName;
                };
                record.ContractAction = clientContractAuditLog.Actions;

            }
            if (action == "InvoicePrequency")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewInvoicePrequency;
                record.PrevValue = clientContractAuditLog.PrevInvoicePrequency;
                record.Entity = clientContractAuditLog.Entity;
                if (spStaff != null)
                {
                    record.ActionBy = spStaff.SfName;
                }
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "LicencedDbs")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewLicencedDbs.ToString();
                record.PrevValue = clientContractAuditLog.PrevLicencedDbs.ToString();
                record.Entity = clientContractAuditLog.Entity;
                if (spStaff != null)
                {
                    record.ActionBy = spStaff.SfName;
                }
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "LicencedDbsFee")
            {
                record.Action = action;
                record.NewValue ="&"+ clientContractAuditLog.NewLicencedDbsFee;
                record.PrevValue = "$" + clientContractAuditLog.PrevLicencedDbsFee;
                record.Entity = clientContractAuditLog.Entity;
                if (spStaff != null)
                {
                    record.ActionBy = spStaff.SfName;
                }
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "LicencedUsers")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewLicencedUsers.ToString();
                record.PrevValue = clientContractAuditLog.PrevLicencedUsers.ToString();
                record.Entity = clientContractAuditLog.Entity;
                if (spStaff != null)
                {
                    record.ActionBy = spStaff.SfName;
                }
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "SupportIncluded")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewSupportIncluded.ToString();
                record.PrevValue = clientContractAuditLog.PrevSupportIncluded.ToString();
                record.Entity = clientContractAuditLog.Entity;
                if (spStaff != null)
                {
                    record.ActionBy = spStaff.SfName;
                }
                record.ContractAction = clientContractAuditLog.Actions;
            }
            return record;
        }
        public ClientContractAuditLogListEnvelope GetListByDateEnvelope(ClientContractAuditLogListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<ClientContractAuditLog> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            list = list.Where(x => x.ActionDate.HasValue).DistinctBy(x => x.ActionDate.Value.Date).ToList();
            foreach (ClientContractAuditLog item in list)
            {
                SpContract contract = this._ctx.SpContracts.FirstOrDefault(x => x.CoCurecno == (int?)item.RecordNo);
                SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == (int?)item.ActionBy);
                if (spStaff != null)
                {
                    item.ActionByName = spStaff.SfName;
                }
                if (contract != null)
                {

                    SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == (int?)contract.CoCurecno);
                    if (spStaff != null)
                    {
                        item.ClientName = client.CuName;
                    }
                }
                item.IsShow = 0;
                List<ClientContractAuditLog> listByDate = this._ctx.ClientContractAuditLogs.Where(x => x.ActionDate.Value.Date == item.ActionDate.Value.Date).ToList();
                item.ActionList = new List<AuditLog>();
                foreach (ClientContractAuditLog data in listByDate)
                {

                    item.ActionList = new List<AuditLog>();
                    if (item.NewFee != null)
                    {
                        item.ActionList.Add(this.makeRecord(item, "Fee"));
                    }
                    if (item.NewAnniversaryMonth != null)
                    {
                        item.ActionList.Add(this.makeRecord(item, "AnniversaryMonth")); ;
                    }
                    if (item.NewInvoicePrequency != null)
                    {
                        item.ActionList.Add(this.makeRecord(item, "InvoicePrequency"));
                    }
                    if (item.NewLicencedDbs != null)
                    {
                        item.ActionList.Add(this.makeRecord(item, "LicencedDbs"));
                    }
                    if (item.NewLicencedDbsFee != null)
                    {
                        item.ActionList.Add(this.makeRecord(item, "LicencedDbsFee"));
                    }
                    if (item.NewLicencedUsers != null)
                    {
                        item.ActionList.Add(this.makeRecord(item, "LicencedUsers"));
                    }
                    if (item.NewSupportIncluded != null)
                    {
                        item.ActionList.Add(this.makeRecord(item, "SupportIncluded"));
                    }
                }
            }
            return new ClientContractAuditLogListEnvelope(totalRecordCount, list);
        }
    }
}
