using DAOTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;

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
            if (!String.IsNullOrEmpty(listHelper.Subject))
            {
                predicate = predicate.And(p => p.Subject.Contains(listHelper.Subject));
            }
            if (!String.IsNullOrEmpty(listHelper.QuickSearch))
            {
                predicate = predicate.And(p => p.Recno.ToString().Equals(listHelper.QuickSearch.ToLower()) || p.Subject.ToLower().StartsWith(listHelper.QuickSearch.ToLower()) || p.Description.ToLower().StartsWith(listHelper.QuickSearch.ToLower())  || p.SiteId.ToLower().StartsWith(listHelper.QuickSearch.ToLower()));
            }
            query = OrderByExt.OrderBy(query.Where(predicate), String.IsNullOrEmpty(listHelper.orderByParam) ? "Recno" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
        public Supportissue Get(int recNo)
        {
            return this._ctx.Supportissues.FirstOrDefault(x => x.Recno == recNo);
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
