using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using DAOTier.UtilDtos;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.Text.RegularExpressions;

namespace DAOTier.Repository
{
    public class SupportIssueRepository
    {
        private localdbContext _ctx;

        public SupportIssueRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public SupportIssueListEnvelope GetListEnvelope(SupportIssueListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Supportissue> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new SupportIssueListEnvelope(totalRecordCount, list);
        }
        public IQueryable<Supportissue> GetQueryCriterion(SupportIssueListHelper listHelper)
        {
            this.SetAdvancedGridFilters(listHelper);
            IQueryable<Supportissue> query = this._ctx.Supportissues;
            var predicate = PredicateBuilder.True<Supportissue>();

            if (listHelper.Recno > 0)
            {
                predicate = predicate.And(p => p.Recno.Equals(listHelper.Recno));
            }
            if (!String.IsNullOrEmpty(listHelper.SiteId))
            {
                predicate = predicate.And(p => p.SiteId.Contains(listHelper.SiteId));
            }
            if (listHelper.Issuetype > 0)
            {
                predicate = predicate.And(p => p.Issuetype.Equals(listHelper.Issuetype));
            }
            if (listHelper.Priority > 0)
            {
                predicate = predicate.And(p => p.Priority.Equals(listHelper.Priority));
            }
            if (listHelper.Status > 0)
            {
                predicate = predicate.And(p => p.Status.Equals(listHelper.Status));
            }
            if (!String.IsNullOrEmpty(listHelper.Subject))
            {
                predicate = predicate.And(p => p.Subject.Contains(listHelper.Subject));
            }
            if (!String.IsNullOrEmpty(listHelper.Description))
            {
                predicate = predicate.And(p => p.Description.Contains(listHelper.Description));
            }
            if (!String.IsNullOrEmpty(listHelper.Resolution))
            {
                predicate = predicate.And(p => p.Resolution.Contains(listHelper.Resolution));
            }
            if (!String.IsNullOrEmpty(listHelper.FirstRespondedBy))
            {
                predicate = predicate.And(p => p.FirstRespondedBy.Contains(listHelper.FirstRespondedBy));
            }
            if (!String.IsNullOrEmpty(listHelper.Reportedby))
            {
                predicate = predicate.And(p => p.Reportedby.Contains(listHelper.Reportedby));
            }
            if (!String.IsNullOrEmpty(listHelper.Assignedto))
            {
                predicate = predicate.And(p => p.Assignedto.Contains(listHelper.Assignedto));
            }
            if (listHelper.Totalsupporttime > 0)
            {
                predicate = predicate.And(p => p.Totalsupporttime.Equals(listHelper.Totalsupporttime));
            }
            if (listHelper.Totalbillabletime > 0)
            {
                predicate = predicate.And(p => p.Totalbillabletime.Equals(listHelper.Totalbillabletime));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Recno.ToString().Equals(listHelper.QuickSearch.ToLower()) || p.SiteId.ToLower().Contains(listHelper.QuickSearch.ToLower())|| p.Subject.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.Description.ToLower().Contains(listHelper.QuickSearch.ToLower())  || p.FirstRespondedBy.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.Assignedto.ToLower().Contains(listHelper.QuickSearch.ToLower()) || p.Totalsupporttime.ToString().Equals(listHelper.QuickSearch.ToLower()) || p.Totalbillabletime.ToString().Equals(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Supportissue Get(int recNo)
        {
            return this._ctx.Supportissues.AsNoTracking().FirstOrDefault(x => x.Recno == recNo);
        }

        public void Create(Supportissue supportissue)
        {
            Supportissue Supportissue_dbInstance = this._ctx.Supportissues.FirstOrDefault(x => x.Recno.Equals(supportissue.Recno));
            if (Supportissue_dbInstance != null)
            {
                throw new Exception("Problem while creating Support Issue");
            }
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    if (Supportissue_dbInstance == null)
                    {
                        this._ctx.Supportissues.Add(supportissue);
                    }
                    this._ctx.SaveChanges();
                    this.AttachmentList(supportissue);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Support Issue. Error: {0}", ex.Message));
                }
            }
        }
        private void SetAdvancedGridFilters(SupportIssueListHelper listHelper)
        {
            if (string.IsNullOrEmpty(listHelper.advancedFilters)) return;

            List<GridFilter> filters = new List<GridFilter>();

            listHelper.advancedFilters = listHelper.advancedFilters.Replace("[", "");
            listHelper.advancedFilters = listHelper.advancedFilters.Replace("]", "");


            foreach (Match match in Regex.Matches(listHelper.advancedFilters, @"\{[^}]+\}"))
            {
                if (match.Value.StartsWith("{"))
                {
                    string param = match.Value.Trim().Replace("{", "").Replace("}", "").Replace("(", "").Replace(")", "");
                    string[] tokens = param.Split(',');
                    if (tokens.Length < 2) continue;
                    filters.Add(new GridFilter(tokens[0].Split(':')[1].Trim('"'), "eq", tokens[1].Split(':')[1].Trim('"')));
                }
            }

            foreach (GridFilter filter in filters)
            {
                switch (filter.property)
                {
                    case "siteId":
                        listHelper.SiteId = filter.value == "null" ? null : filter.value;
                        break;
                    case "issueType":
                        if (filter.value == "Bug")
                        {
                            listHelper.Issuetype = 1;
                        }
                        if (filter.value == "Enhancement")
                        {
                            listHelper.Issuetype = 2;
                        }
                        if (filter.value == "New Feature")
                        {
                            listHelper.Issuetype = 3;
                        }
                        if (filter.value == "Query")
                        {
                            listHelper.Issuetype = 4;
                        }
                        if (filter.value == "Task")
                        {
                            listHelper.Issuetype = 5;
                        }
                        
                        break;
                    case "priority":
                        if (filter.value == "Low")
                        {
                            listHelper.Priority = 1;
                        }
                        if (filter.value == "Medium")
                        {
                            listHelper.Priority = 2;
                        }
                        if (filter.value == "High")
                        {
                            listHelper.Priority = 3;
                        }
                        break;
                    case "status":
                        if (filter.value == "Open")
                        {
                            listHelper.Status = 1;
                        }
                        if (filter.value == "Resolved")
                        {
                            listHelper.Status = 2;
                        }
                        if (filter.value == "Re-Open")
                        {
                            listHelper.Status = 3;
                        }
                        if (filter.value == "In Progress")
                        {
                            listHelper.Status = 4;
                        }
                        if (filter.value == "In Review")
                        {
                            listHelper.Status = 5;
                        }
                        break;

                    case "firstRespondedBy":
                        listHelper.FirstRespondedBy = filter.value == "null" ? null : filter.value;
                        break;
                   /* case "issueDescription":
                        listHelper.Description = filter.value == "null" ? null : filter.value;
                        break;
                    case "resolution":
                        listHelper.Resolution = filter.value == "null" ? null : filter.value;
                        break;*/

                    case "reportedBy":
                        listHelper.Reportedby = filter.value == "null" ? null : filter.value;
                        break;
                    case "assignedTo":
                        listHelper.Reportedby = filter.value == "null" ? null : filter.value;
                        break;                      
                   /* case "totalSupportTime":
                        if (filter.value == "null")
                        {
                            listHelper.Totalsupporttime = 0;
                        }
                        else
                        {
                            listHelper.Totalsupporttime = Int32.Parse((filter.value));
                        }
                        
                        break;
                    case "totalBillableTime":
                        if (filter.value == "null")
                        {
                            listHelper.Totalbillabletime = 0;
                        }
                        else
                        {
                            listHelper.Totalbillabletime = Int32.Parse((filter.value));
                        }*/
                        
                        break;
                    default:
                        break;
                }
            }
        }

        private void AttachmentList(Supportissue supportissue)
        {
            this._ctx.Database.ExecuteSqlRaw(string.Format("DELETE FROM supportissue_attachment WHERE supportissue_recno={0}", supportissue.Recno));
            this._ctx.SaveChanges();
            if (supportissue.AttachmentList != null && supportissue.AttachmentList.Count > 0)
            {
                foreach (var attachment in supportissue.AttachmentList)
                {
                    attachment.SupportissueRecno = supportissue.Recno;
                    attachment.AttachmentedBy = supportissue.LogBy;
                    attachment.Date = LocalDateTime.FromDateTime(DateTime.Now);
                    this._ctx.SupportissueAttachments.Add(attachment);
                    this._ctx.SaveChanges();
                }
            }
        }

        public void Update(Supportissue supportissue)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    Supportissue supportissue1 = _ctx.Supportissues.AsNoTracking().Where(x => x.Recno == supportissue.Recno).FirstOrDefault();
                    if (supportissue1 != null)
                    {
                        supportissue.Loggedby = supportissue1.Loggedby;
                        supportissue.Loggedon = supportissue1.Loggedon;
                        this._ctx.Supportissues.Update(supportissue);
                        this._ctx.SaveChanges();
                    }
                    this.AttachmentList(supportissue);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Support Issue. Error: {0}", ex.Message));
                }
            }
        }

        public List<SupportNote> GetIssueNotesByRecNo(string orderBy, long supportRecno)
        {
            if (string.IsNullOrEmpty(orderBy) || orderBy == "undefined")
            {
                orderBy = "DESC";
            }
            string selectedQuery = (string.Format("rec_no ='{0}'", supportRecno));
            var result = this._ctx.SupportNotes.FromSqlRaw<SupportNote>(String.Format("SELECT * FROM support_note WHERE support_recno ='{0}' order by rec_no {1}", supportRecno, orderBy));
            List<Login> loginList = this._ctx.Logins.ToList();
            foreach (SupportNote SupportNote in result)
            {
                Login login = loginList.Where(x => x.Name == SupportNote.CreatedBy).FirstOrDefault();
                if (login != null)
                {
                    SupportNote.CreatedBy = login.Name;
                }
                SupportNote.avatarInitialCreated = "AV";
                SupportNote.avatarInitialModified = "AV";
                SupportNote.viewNote = SupportNote.Note;
                SupportNote.Note = SupportNote.Note.Replace("<Br>", "\n");

                string caltime = SupportNote.CreationDate.ToString();
                DateTime time = DateTime.Parse(caltime);

                SupportNote.dateCreated = time.ToString();
                SupportNote.dateCreated = SupportNote.dateCreated.Replace("T", " ");
                SupportNote.dateCreated = SupportNote.dateCreated.Replace("Z", " ");
            }
            return result.ToList<SupportNote>();
        }

        public SupportNote GetNoteByRecNo(int recNo)
        {
            return this._ctx.SupportNotes.AsNoTracking().FirstOrDefault(x => x.RecNo == recNo);
        }

        public SupportNote CreateIssueNotes(SupportNote supportNote)
        {
            this._ctx.SupportNotes.Add(supportNote);
            this._ctx.SaveChanges();
            return supportNote;
        }
        public SupportNote UpdateIssueNotes(SupportNote supportNote)
        {
            this._ctx.SupportNotes.Update(supportNote);
            this._ctx.SaveChanges();
            return supportNote;
        }

        public void DeleteIssueNotesByRecNo(int recNo)
        {
            string query = String.Format("DELETE FROM support_note WHERE rec_no={0}", recNo);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        public SupportIssueTimelineLog CreateTimeLineLog(SupportIssueTimelineLog supportIssueTimelineLog)
        {
            this._ctx.SupportIssueTimelineLogs.Add(supportIssueTimelineLog);
            this._ctx.SaveChanges();
            return supportIssueTimelineLog;
        }
        public List<SupportIssueTimelineLog> GetIssueimeLineLogListByIssueId(long masterRecNo, long subMasterRecNo)
        {
            string selectedQuery = (string.Format("master_rec_no={0} order by rec_no desc", masterRecNo));
            if (subMasterRecNo != 0)
            {
                string subMasterRecNoIn = subMasterRecNo.ToString();
                List<SupportNote> IssueNotes = this._ctx.SupportNotes.Where(x => x.SupportRecno == subMasterRecNo).ToList();
                selectedQuery = (string.Format("submaster_rec_no In ({0}) order by rec_no desc", subMasterRecNoIn));
            }

            var result = this._ctx.SupportIssueTimelineLogs.FromSqlRaw<SupportIssueTimelineLog>(String.Format("SELECT * FROM support_issue_timeline_log WHERE {0}", selectedQuery));
            return result.ToList<SupportIssueTimelineLog>();
        }
        public void changeIssueStatus(int recno, string status)
        {
            String query = String.Format("UPDATE Supportissue SET status='{1}' WHERE recno='{0}' ", recno, status);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }

        public void DeleteSiteSupport(int recno)
        {
            string query = string.Format("delete from supportissue where recno={0}", recno);
            this._ctx.Database.ExecuteSqlRaw(query);
            this._ctx.SaveChanges();
        }
    }
}
