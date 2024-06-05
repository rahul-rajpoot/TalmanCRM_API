using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessTeir.BusinessObjects
{
    public class SupportIssueManager : RootManager
    {
        public SupportIssueManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }

        public SupportIssueListEnvelope GetListEnvelope(SupportIssueListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new SupportIssueListHelper();
            }
            return GetSupportIssueRepository().GetListEnvelope(listHelper);
        }

        public Supportissue Get(int recno)
        {
            Supportissue supportissue = GetSupportIssueRepository().Get(recno);
            if (supportissue != null)
            {
                Site site = _ctx.Sites.Where(x => x.SiteId == supportissue.SiteId).FirstOrDefault();
                if (site != null)
                {
                    supportissue.Site = site.companyWithSiteId;
                }
                Login login = GetLoginRepository().GetByLoginId(supportissue.Loggedby);
                if (login != null)
                {
                    supportissue.LogBy = login.Name;
                }
                Login login1 = GetLoginRepository().GetByLoginId(supportissue.Assignedto);
                if (login1 != null)
                {
                    supportissue.AssignName = login1.Name;
                }
                if (!(supportissue.Attachedissue == null || supportissue.Attachedissue == ""))
                {
                    string[] issueNumbersStr = supportissue.Attachedissue.Split(',');
                    int[] issueNumbers = issueNumbersStr.Select(int.Parse).ToArray();
                    supportissue.Attachedissue = "";
                    string storeAttachedissue = string.Empty;
                    foreach (int recNo in issueNumbers)
                    {
                        Supportissue issueSpport = GetSupportIssueRepository().Get(recNo);
                        storeAttachedissue = issueSpport.Recno + " " + "|" + " " + issueSpport.Subject + "+";
                        supportissue.Attachedissue += storeAttachedissue;
                    }
                }
                List<SupportissueAttachment> supportissueAttachment = this._ctx.SupportissueAttachments.AsNoTracking().Where(x => x.SupportissueRecno == supportissue.Recno).ToList();
                supportissue.AttachmentList = supportissueAttachment.ToList();
            }
            return supportissue;
        }
        public void Create(Supportissue supportissue)
        {
            supportissue.LogBy = this._signedInUserPrivilege.loginId;
            if (supportissue.Recno == 0)
            {
                supportissue.Loggedby = this._signedInUserPrivilege.loginId;
                supportissue.Loggedon = LocalDateTime.FromDateTime(DateTime.Now);
            }
            if (supportissue.Recno > 0)
            {
                this.Update(supportissue);
                return;
            }
            GetSupportIssueRepository().Create(supportissue);
        }

        public void Update(Supportissue supportissue)
        {
            Supportissue getSupportissue = this.Get(supportissue.Recno);
            GetSupportIssueRepository().Update(supportissue);

            if (supportissue.SiteId != getSupportissue.SiteId || supportissue.Issuetype != getSupportissue.Issuetype || supportissue.Priority != getSupportissue.Priority || supportissue.Status != getSupportissue.Status ||
                supportissue.Reportedby != getSupportissue.Reportedby || supportissue.Assignedto != getSupportissue.Assignedto || supportissue.Totalbillabletime != getSupportissue.Totalbillabletime ||
                supportissue.Totalsupporttime != getSupportissue.Totalsupporttime || supportissue.Subject != getSupportissue.Subject || supportissue.Description != getSupportissue.Description ||
                supportissue.Resolution != getSupportissue.Resolution || supportissue.AttachmentList.Count != getSupportissue.AttachmentList.Count)
            {
                SupportIssueTimelineLog supportIssueTimelineLog = new SupportIssueTimelineLog();
                supportIssueTimelineLog.MasterRecNo = (long)supportissue.Recno;
                supportIssueTimelineLog.SubmasterRecNo = supportissue.Recno;
                supportIssueTimelineLog.SubmasterName = null;
                supportIssueTimelineLog.ActionType = 1;
                supportIssueTimelineLog.ActionTypeName = "Issue Updated";
                supportIssueTimelineLog.Description = null;
                supportIssueTimelineLog.CreationDate = LocalDateTime.FromDateTime(DateTime.Now);
                supportIssueTimelineLog.CreatedBy = this._signedInUserPrivilege.name;
                GetSupportIssueRepository().CreateTimeLineLog(supportIssueTimelineLog);
            }
        }

        public List<SupportNote> GetIssueNotesList(string orderBy, long supportRecno)
        {
            List<SupportNote> supportnotelist = GetSupportIssueRepository().GetIssueNotesByRecNo(orderBy, supportRecno);
            return supportnotelist;
        }

        public void supportNote(SupportNote supportNote)
        {
            SupportIssueTimelineLog supportIssueTimelineLog = new SupportIssueTimelineLog();
            supportIssueTimelineLog.MasterRecNo = (long)supportNote.SupportRecno;
            supportIssueTimelineLog.SubmasterRecNo = supportNote.RecNo;
            supportIssueTimelineLog.SubmasterName = null;
            supportIssueTimelineLog.ActionType = 1;
            supportIssueTimelineLog.ActionTypeName = "Note added";
            supportIssueTimelineLog.Description = null;
            supportIssueTimelineLog.CreationDate= LocalDateTime.FromDateTime(DateTime.Now);
            supportIssueTimelineLog.CreatedBy = this._signedInUserPrivilege.name;

            supportNote.CreationDate = SystemClock.Instance.GetCurrentInstant();
            supportNote.CreatedBy = this._signedInUserPrivilege.name;
            supportNote.Note = supportNote.Note.Replace("\n", "<Br>");
            if (supportNote.RecNo > 0)
            {
                SupportNote dbSupportNote = GetSupportIssueRepository().GetNoteByRecNo(supportNote.RecNo);

                supportIssueTimelineLog.ActionType = 2;
                supportIssueTimelineLog.ActionTypeName = "Note updated";
                if (dbSupportNote != null)
                {
                    if (!string.IsNullOrEmpty(dbSupportNote.Title) && dbSupportNote.Title != supportNote.Title)
                    {
                        supportIssueTimelineLog.Description = string.IsNullOrEmpty(supportIssueTimelineLog.Description) ? supportNote.Title : supportIssueTimelineLog.Description + "<br/>" + supportNote.Title;
                    }
                    if (!string.IsNullOrEmpty(dbSupportNote.Note) && dbSupportNote.Note != supportNote.Note)
                    {
                        supportIssueTimelineLog.Description = string.IsNullOrEmpty(supportIssueTimelineLog.Description) ? supportNote.Note : supportIssueTimelineLog.Description + "<br/>" + supportNote.Note;
                    }
                    if (string.IsNullOrEmpty(dbSupportNote.Title))
                    {
                        supportIssueTimelineLog.Description = string.IsNullOrEmpty(supportIssueTimelineLog.Description) ? supportNote.Title : supportIssueTimelineLog.Description + "<br/>" + supportNote.Title;
                    }
                    supportNote.CreationDate = dbSupportNote.CreationDate;

                }
                GetSupportIssueRepository().UpdateIssueNotes(supportNote);
            }
            else
            {
                supportNote.CreationDate = SystemClock.Instance.GetCurrentInstant();
                GetSupportIssueRepository().CreateIssueNotes(supportNote);
                supportIssueTimelineLog.SubmasterRecNo = supportNote.RecNo;
                supportIssueTimelineLog.Description = string.IsNullOrEmpty(supportNote.Note) ? null : supportNote.Note;
            }
            if (!string.IsNullOrEmpty(supportIssueTimelineLog.Description))
            {
                GetSupportIssueRepository().CreateTimeLineLog(supportIssueTimelineLog);
            }
        }

        public void DeleteIssueNotesByRecNo(int recNo)
        {
            SupportIssueTimelineLog supportIssueTimelineLog = new SupportIssueTimelineLog();
            SupportNote dbInstance = GetSupportIssueRepository().GetNoteByRecNo(recNo);
            supportIssueTimelineLog.MasterRecNo = (long)dbInstance.SupportRecno;
            supportIssueTimelineLog.SubmasterRecNo = dbInstance.RecNo;
            supportIssueTimelineLog.SubmasterName = null;
            supportIssueTimelineLog.ActionType = 3;
            supportIssueTimelineLog.ActionTypeName = "Note deleted";
            supportIssueTimelineLog.Description = dbInstance.Note;
            supportIssueTimelineLog.CreationDate = LocalDateTime.FromDateTime(DateTime.Now);
            supportIssueTimelineLog.CreatedBy = this._signedInUserPrivilege.name;

            GetSupportIssueRepository().CreateTimeLineLog(supportIssueTimelineLog);
            GetSupportIssueRepository().DeleteIssueNotesByRecNo(recNo);
        }

        public List<SupportIssueTimelineLog> GetIssueTimeLineLogList(long masterRecNo, long subMasterRecNo)
        {
            List<SupportIssueTimelineLog> supportIssueTimelineLog = GetSupportIssueRepository().GetIssueimeLineLogListByIssueId(masterRecNo, subMasterRecNo);
            return supportIssueTimelineLog;

        }

        public void changeSupportIssueStatus(int recno, string status)
        {
            Supportissue supportissue = GetSupportIssueRepository().Get(recno);
            SupportIssueTimelineLog supportIssueTimelineLog = new SupportIssueTimelineLog();
            supportIssueTimelineLog.MasterRecNo  = (long)supportissue.Recno;
            supportIssueTimelineLog.SubmasterRecNo = 0;
            supportIssueTimelineLog.SubmasterName  = null;
            supportIssueTimelineLog.ActionType = 4;
            supportIssueTimelineLog.ActionTypeName = "Status Updated";
            supportIssueTimelineLog.CreationDate = LocalDateTime.FromDateTime(DateTime.Now);
            supportIssueTimelineLog.CreatedBy = this._signedInUserPrivilege.name;
            string action = null;
            if (status == "3")
            {
                action = "Re-Open";
            }
            if (status == "2")
            {
                action = "Resolved";
            }
            if (status == "4")
            {
                action = "In Progress";
            }
            if (status == "5")
            {
                action = "In Review";
            }
            supportIssueTimelineLog.Description = action;

            GetSupportIssueRepository().CreateTimeLineLog(supportIssueTimelineLog);
            GetSupportIssueRepository().changeIssueStatus(recno, status);
        }

        public void DeleteSiteSupport(int recno)
        {
            GetSupportIssueRepository().DeleteSiteSupport(recno);
        }
    }
}
