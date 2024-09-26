using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.Exceptions;
using DAOTier.UtilDtos;
using System.Text.RegularExpressions;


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
                item.ActionByName = this.setActionByName(item);
                item.ClientName = this.setClientName(item);
            }
            return new ClientContractAuditLogListEnvelope(totalRecordCount, list);
        }
        public IQueryable<ClientContractAuditLog> GetQueryCriterion(ClientContractAuditLogListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<ClientContractAuditLog> query = this._ctx.ClientContractAuditLogs;
            var predicate = PredicateBuilder.True<ClientContractAuditLog>();

            if (listHelper.RecNo > 0)
            {
                predicate = predicate.And(p => p.RecNo == listHelper.RecNo);
            }
            if (listHelper.ActionBy > 0)
            {
                predicate = predicate.And(p => p.ActionBy == listHelper.ActionBy);
            }
            if (!String.IsNullOrEmpty(listHelper.Actions))
            {
                predicate = predicate.And(p => p.Actions == listHelper.Actions);
            }
            if (listHelper.ActionDate != null)
            {
                predicate = predicate.And(p => p.ActionDate >= (listHelper.ActionDate));
            }
            if (listHelper.RecordNo > 0)
            {
                predicate = predicate.And(p => p.RecordNo == listHelper.RecordNo);
            }
            if (listHelper.CpiIncrementRecNo > 0)
            {
                predicate = predicate.And(p => p.CpiIncrementRecNo == listHelper.CpiIncrementRecNo);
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
                item.ActionByName = this.setActionByName(item);
                item.ClientName = this.setClientName(item);
                //item.ClientName = this.setClientNameForCPiHistory();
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
            return new ClientContractAuditLogListEnvelope(totalRecordCount, list);
        }
        public AuditLog makeRecord(ClientContractAuditLog clientContractAuditLog, string action)
        {
           
            AuditLog record = new AuditLog();
            record.ActionBy = this.setActionByName(clientContractAuditLog);
            record.ClientName = this.setClientName(clientContractAuditLog);
            if (action == "Fee")
            {
                record.Action = action;
                record.NewValue = "$" + clientContractAuditLog.NewFee;
                record.PrevValue = "$" + clientContractAuditLog.PrevFee;
                record.Entity = clientContractAuditLog.Entity;
               
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "AnniversaryMonth")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewAnniversaryMonth;
                record.PrevValue = clientContractAuditLog.PrevAnniversaryMonth;
                record.Entity = clientContractAuditLog.Entity;
                
                record.ContractAction = clientContractAuditLog.Actions;

            }
            if (action == "InvoiceFrequency")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewInvoicePrequency;
                record.PrevValue = clientContractAuditLog.PrevInvoicePrequency;
                record.Entity = clientContractAuditLog.Entity;
                
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "LicencedDbs")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewLicencedDbs.ToString();
                record.PrevValue = clientContractAuditLog.PrevLicencedDbs.ToString();
                record.Entity = clientContractAuditLog.Entity;
                
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "LicencedDbsFee")
            {
                record.Action = action;
                record.NewValue = "&" + clientContractAuditLog.NewLicencedDbsFee;
                record.PrevValue = "$" + clientContractAuditLog.PrevLicencedDbsFee;
                record.Entity = clientContractAuditLog.Entity;
                
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "LicencedUsers")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewLicencedUsers.ToString();
                record.PrevValue = clientContractAuditLog.PrevLicencedUsers.ToString();
                record.Entity = clientContractAuditLog.Entity;
                
                record.ContractAction = clientContractAuditLog.Actions;
            }
            if (action == "SupportIncluded")
            {
                record.Action = action;
                record.NewValue = clientContractAuditLog.NewSupportIncluded.ToString();
                record.PrevValue = clientContractAuditLog.PrevSupportIncluded.ToString();
                record.Entity = clientContractAuditLog.Entity;
                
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

                item.ActionByName = this.setActionByName(item);
                item.ClientName = this.setClientName(item);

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
        private string setClientName(ClientContractAuditLog item)
        {
            if (item.RecordNo != null && item.RecordNo != 0)
            {
                SpContract contract = this._ctx.SpContracts.FirstOrDefault(x => x.CoRecno == (int?)item.RecordNo);
                if (contract != null)
                {
                    SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == (int?)contract.CoCurecno);
                    if (client != null)
                    {
                        item.ClientName = client.CuName;
                    }

                }
            }
            else {
                CpiIncrement cpiIncrement = this._ctx.CpiIncrements.FirstOrDefault(x => x.RecNo == (int?)item.CpiIncrementRecNo);
                if (cpiIncrement != null)

                {
                    if (cpiIncrement.ClientRecNo!=null && cpiIncrement.ClientRecNo != 0)
                    {
                        SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == (int?)cpiIncrement.ClientRecNo);
                        if (client != null)
                        {
                            item.ClientName = client.CuName;
                        }                        
                    }                   
                }

            }

            return item.ClientName;
        }
        //private string setClientNameForCPiHistory(ClientContractAuditLog item)
        //{
        //    CpiIncrement cpiIncrement = this._ctx.CpiIncrements.FirstOrDefault(x => x.RecNo == (int?)item.RecordNo);
        //    if (cpiIncrement != null)
        //    {
        //        SpClient client = this._ctx.SpClients.FirstOrDefault(x => x.CuRecno == (int?)cpiIncrement.ClientRecNo);
        //        if (client != null)
        //        {
        //            item.ClientName = client.CuName;
        //        }
        //    }
        //    return item.ClientName;
        //}
        private string setActionByName(ClientContractAuditLog item)
        {
            SpStaff spStaff = this._ctx.SpStaffs.FirstOrDefault(x => x.SfRecno == (int?)item.ActionBy);
            if (spStaff != null)
            {
                item.ActionByName = spStaff.SfName;
            }
            return item.ActionByName;
        }

        private void SetAdvancedGridFilters(ClientContractAuditLogListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;
            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");

            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "ClientName":
                        listHelper.Actions = filter.value;
                        break;

                    case "actions":
                        listHelper.Actions = filter.value;
                        break;

                    case "actionBy":
                        listHelper.ActionBy = int.Parse( filter.value);
                        break;

                    case "actionDate":
                        string Cmpstrtdt = filter.value.Replace("T00", "");
                        listHelper.ActionDate = DateTime.Parse(Cmpstrtdt);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
