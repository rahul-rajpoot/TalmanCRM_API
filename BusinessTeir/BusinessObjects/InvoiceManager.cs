using Business.Facade;
using BusinessTeir.Framework.Utils;
using DAOTier.ListEnvelopes;
using BusinessTeir.ExportImport.Export.Invoicing;
using DAOTier.ListHelpers;
using EntityModel.Models;
using DAOTier.Exceptions;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using System.Text.RegularExpressions;

namespace BusinessTeir.BusinessObjects
{
    public class InvoiceManager : RootManager
    {
        protected BusinessContext _btx;
        public InvoiceManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
            _btx = new BusinessContext(this._signedInUserPrivilege);

        }
        public InvoiceListEnvelope GetListEnvelope(InvoiceListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new InvoiceListHelper();
            }
            InvoiceListEnvelope invoiceListEnvelope= GetInvoiceRepository().GetListEnvelope(listHelper);

            foreach (Invoice invoice in invoiceListEnvelope.results)
            {
                SpClient spClient = GetClientRepository().GetByCuRecno(invoice.CuRecNo);
                if (spClient!=null)
                {
                    invoice.ClientName = spClient.CuName;
                }
                
                List<InvoiceItem> invoiceItems = GetInvoiceItemRepository().GetListByInvoiceNumber(invoice.InvoiceNumber);
                invoice.invoiceItemList = invoiceItems;
            }
            return invoiceListEnvelope;
        }
        public void Create(Invoice invoice)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = String.Format("SELECT * FROM Setting where next_invoice_number =(Select Max(next_invoice_number) from Setting)");
                    Setting db_setting = this._ctx.Settings.FromSqlRaw(query).FirstOrDefault();
                    if (invoice.InvoiceNumber == null)
                    {
                        invoice.InvoiceNumber = db_setting.NextInvoiceNumber;
                    }
                    Setting setting = new Setting();
                    string input = db_setting.NextInvoiceNumber;
                    string pattern = @"\d+";
                    Match match = Regex.Match(input, pattern);
                    if (match.Success)
                    {
                        int num = int.Parse(match.Value);
                        num++;
                        string newNum = num.ToString("D6");
                        string output = Regex.Replace(input, pattern, newNum);
                        Console.WriteLine(output);
                        setting.NextInvoiceNumber = output;
                    }
                    GetSettingRepository().Create(setting);
                    invoice.IssueDate = DateTime.Now;
                    invoice.OutstandingAmount = invoice.InvoiceTotalInclGst - invoice.PaidAmount;
                    invoice.Status = 2;
                    invoice.Currency = "$";
                    GetInvoiceRepository().Create(invoice);
                    this._ctx.Database.ExecuteSqlRaw(string.Format("delete from invoice_item where  invoice_number ='{0}'", invoice.InvoiceNumber));
                    this._ctx.SaveChanges();
                    foreach (InvoiceItem item in invoice.invoiceItemList)
                    {
                        item.InvoiceNumber = invoice.InvoiceNumber;
                        GetInvoiceItemRepository().Create(item);
                    }
                    InvoiceItem invoiceItem = GetInvoiceItemRepository().Get(invoice.InvoiceNumber);

                    SpClient spClient = GetClientRepository().GetByCuRecno(invoice.CuRecNo);
                    spClient.TotalDueAmount = (spClient.TotalDueAmount == null ? 0 : spClient.TotalDueAmount) + invoice.InvoiceTotalInclGst;
                    GetClientRepository().Update(spClient);

                    SpStaff spStaff = GetStaffRepository().Get(this._signedInUserPrivilege.recno);
                    Emailqueue emailqueue = new Emailqueue();

                    emailqueue.CreatedBy = this._signedInUserPrivilege.recno.ToString();
                    emailqueue.FromEmail = "tcc@talman.com.au"; ;
                    emailqueue.ToEmail = null;
                    emailqueue.CcEmail = null;
                    emailqueue.BccEmail = null;
                    emailqueue.Subject = invoiceItem.ItemDescription;
                    emailqueue.LastUpdated = DateTime.Now;


                    GetEmailqueueRepository().Create(emailqueue);

                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while creating User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public void Update(Invoice invoice)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    Invoice detail = GetInvoiceRepository().Get(invoice.InvoiceNumber);
                    SpClient spClient = GetClientRepository().GetByCuRecno(invoice.CuRecNo);

                    spClient.TotalDueAmount = (spClient.TotalDueAmount == null ? 0 : spClient.TotalDueAmount) - detail.InvoiceTotalInclGst;
                    invoice.OutstandingAmount = invoice.InvoiceTotalInclGst - invoice.PaidAmount;
                    GetInvoiceRepository().Update(invoice);

                    spClient.TotalDueAmount = (spClient.TotalDueAmount == null ? 0 : spClient.TotalDueAmount) + invoice.InvoiceTotalInclGst;
                    GetClientRepository().Update(spClient);
                    this._ctx.Database.ExecuteSqlRaw(string.Format("delete from invoice_item where  invoice_number ='{0}'", invoice.InvoiceNumber));
                    this._ctx.SaveChanges();
                    foreach (InvoiceItem item in invoice.invoiceItemList)
                    {
                        item.InvoiceNumber = invoice.InvoiceNumber;
                        GetInvoiceItemRepository().Create(item);
                    }
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    transaction.Rollback();
                    throw new Exception("Problem while Update User it's dependents in DB: " + e.StackTrace);
                }
            }
        }
        public Invoice Get(string InvoiceNumber)
        {
            Invoice invoice = GetInvoiceRepository().Get(InvoiceNumber);
            return invoice;
        }
        public List<Invoice> GetInvoiceListByMoRecno(int moRecno)
        {
            List<Invoice> invoiceList = GetInvoiceRepository().GetInvoiceListByMorecno(moRecno);
            return invoiceList;
        }
        public ErrorMessageException PrintInvoice(InvoiceListHelper listHelper)
        {
            ErrorMessageException response = new ErrorMessageException();

            List<Invoice> invoices = GetInvoiceRepository().GetInvoiceList(listHelper);

            response.body = new InvoicePrint(this._btx, this._ctx, this._signedInUserPrivilege).PrintInvoice(invoices);

            response.success = true;
            return response;
        }
        public void onMarkReviewCompleted(string recno)
        {
            Invoice invoice = GetInvoiceRepository().Get(recno);
            invoice.Status = 0;
            GetInvoiceRepository().Update(invoice);
        }
    }
}
