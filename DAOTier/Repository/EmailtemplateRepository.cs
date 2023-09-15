using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using DAOTeir.ListEnvelopes;
using DAOTeir.ListHelpers;
using DAOTeir.Framework.Utils;

namespace DAOTeir.Repository
{
    public class EmailtemplateRepository
    {

        private localdbContext _ctx;

        public EmailtemplateRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }

        public EmailtemplateGridListEnvelope GetGridListEnvelope(EmailtemplateListHelper listHelper)
        {
            var query = GetQueryCriterion(listHelper);
            int totalRecordCount = query.Count();
            List<Emailtemplate> list = query.ToPageList(listHelper.pageNumber, listHelper.pageSize);
            return new EmailtemplateGridListEnvelope(totalRecordCount, list);
        }

        public void Create(Emailtemplate emailtemplate)
        {
            this._ctx.Emailtemplates.Add(emailtemplate);
            this._ctx.SaveChanges();
        }

        public void Update(Emailtemplate emailtemplate)
        {
            this._ctx.Emailtemplates.Update(emailtemplate);
            this._ctx.SaveChanges();
        }

        public void SaveEmailQuequeWithAttachment(Emailqueue emailqueue)
        {
            try
            {
                this._ctx.Emailqueues.Add(emailqueue);
                this._ctx.SaveChanges();

                if (emailqueue.AttachmentList != null && emailqueue.AttachmentList.Count > 0)
                {
                    foreach (var attachment in emailqueue.AttachmentList)
                    {
                        attachment.EmailqueueId = emailqueue.Id;
                        this._ctx.EmailqueueAttachments.Add(attachment);
                        this._ctx.SaveChanges();
                    }
                }
            }
            catch (Exception e)
            {

            }

        }
        public void UpdateEmailQueue(Emailqueue emailqueue)
        {
            this._ctx.Emailqueues.Update(emailqueue);
            this._ctx.SaveChanges();
        }
        public Emailtemplate Get(long Id)
        {
            return this._ctx.Emailtemplates.FirstOrDefault(x => x.Id == Id);
        }
        public List<Emailqueue> GetEmailList()
        {
            return this._ctx.Emailqueues.Where(x => x.Status == 1).ToList();
        }

        public List<Emailtemplate> GetActiveEmailTemplateList(string type)
        {
            return this._ctx.Emailtemplates.Where(x => x.IsEnable == 1 && x.TemplateType == type).ToList();
        }

        public List<EmailtemplateVariable> GetEmailtemplateVariableByType(string type)
        {
            var result = this._ctx.EmailtemplateVariables.FromSqlRaw<EmailtemplateVariable>(String.Format("SELECT * FROM emailtemplate_variable where template_type='{0}' and is_enable='1' order by name asc", type));
            return result.ToList<EmailtemplateVariable>();
        }

        private IQueryable<Emailtemplate> GetQueryCriterion(EmailtemplateListHelper listHelper)
        {
            IQueryable<Emailtemplate> query = this._ctx.Emailtemplates;

            if (listHelper.Id != null)
            {
                query = query.Where(x => x.Id == listHelper.Id);
            }
            if (listHelper.quickSearch != null)
            {
                query = query.Where(x => x.Name.Contains(listHelper.quickSearch) || x.Subject.Contains(listHelper.quickSearch));
            }


            query = OrderByExt.OrderBy(query, String.IsNullOrEmpty(listHelper.orderByParam) ? "recNo" : listHelper.orderByParam, listHelper.isSortOrderDescending);
            return query;
        }
    }
}
