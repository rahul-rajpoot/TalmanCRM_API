using BusinessTeir.Framework.Utils;
using DAOTier.Exceptions;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;
using Edi.DataAccessLayer;
using EntityModel.Models;
using Microsoft.EntityFrameworkCore;
using NodaTime;

using System.Text.RegularExpressions;
namespace BusinessTeir.BusinessObjects
{
    public class InvoiceManager : RootManager
    {
        public InvoiceManager(SignedInUserPrivilege signedInUserPrivilege)
        {
            this._signedInUserPrivilege = signedInUserPrivilege;
        }


        public InvoiceListEnvelope GetListEnvelope(InvoiceListHelper listHelper)
        {
            if (listHelper == null)
            {
                listHelper = new InvoiceListHelper();
            }
            return GetInvoiceRepository().GetListEnvelope(listHelper);
        }

        public Invoice Get(string invoicenumber)
        {
            Invoice invoice = GetInvoiceRepository().Get(invoicenumber);
            if(invoice.Invoicenumber!= null)
            {
                invoice.viewOutstandamount = invoice.Invoicetotalinclgst - invoice.Paidamount;
            }
            
            List<Invoiceitem> invoiceitem = this._ctx.Invoiceitems.Where(x => x.Invoicenumber == invoicenumber).ToList();
            if (invoiceitem.Count != 0)
            {
                invoice.invoiceItemList = invoiceitem;
            }
            Site site = _ctx.Sites.Where(x => x.SiteId == invoice.SiteId).FirstOrDefault();

            if (site != null)
            {
                invoice.AccountName = site.companyWithSiteId;
            }
            return invoice;
        }

        public Invoice Create(Invoice invoice)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    string query = String.Format("SELECT * FROM Setting where next_invoicenumber =(Select Max(next_invoicenumber) from Setting)");
                    Setting setting = this._ctx.Settings.FromSqlRaw(query).FirstOrDefault();
                    string addNextInvoice = setting.InvoicenumberPrefix + setting.NextInvoicenumber;
                    if (invoice.Invoicenumber == null)
                    {
                        invoice.Invoicenumber = addNextInvoice;
                    }
                    Setting setting1 = new Setting();
                    string input = setting.NextInvoicenumber;
                    string pattern = @"\d+";
                    Match match = Regex.Match(input, pattern);
                    if (match.Success)
                    {
                        int num = int.Parse(match.Value);
                        num++;
                        string newNum = num.ToString("D8");
                        string output = Regex.Replace(input, pattern, newNum);
                        Console.WriteLine(output);
                        setting1.NextInvoicenumber = output;
                    }
                    setting1.NextSiteId = "";
                    setting1.InvoicenumberPrefix = setting.InvoicenumberPrefix;
                    GetSettingRepository().Create(setting1);

                    if (invoice.FormattedInvoicedate != null)
                    {
                        invoice.Invoicedate = new LocalDateTime(invoice.FormattedInvoicedate.Year, invoice.FormattedInvoicedate.Month, invoice.FormattedInvoicedate.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
                    }
                    if (invoice.FormattedDuedate != null)
                    {
                        invoice.Duedate = LocalDateTime.FromDateTime(invoice.FormattedDuedate);
                    }
                    invoice.Issuedate = LocalDateTime.FromDateTime(DateTime.Now);
                    invoice.Outstandingamount = invoice.Invoicetotalinclgst - invoice.Paidamount;
                    invoice.Status = 0;
                    invoice.Currency = "$";
                    GetInvoiceRepository().Create(invoice);
                    if (invoice.invoiceItemList != null)
                    {
                        this._ctx.Database.ExecuteSqlRaw(string.Format("delete from invoiceitem where  invoicenumber ='{0}'", invoice.Invoicenumber));
                        this._ctx.SaveChanges();
                        foreach (Invoiceitem invoiceitem in invoice.invoiceItemList)
                        {
                            Invoiceitem invoiceitem1= new Invoiceitem();
                            if (invoiceitem.Itemcode != null)
                            {
                                invoiceitem1.Invoicenumber = invoice.Invoicenumber;
                                invoiceitem1.Linetype = invoiceitem.Linetype;
                                invoiceitem1.Itemcode = invoiceitem.Itemcode;
                                invoiceitem1.Itemdescription = invoiceitem.Itemdescription;
                                invoiceitem1.Unitpriceextax= invoiceitem.Unitpriceextax;
                                invoiceitem1.Quantity= invoiceitem.Quantity;
                                invoiceitem1.Linetotalextax = invoiceitem.Linetotalextax;
                                invoiceitem1.Unitpriceinctax = ((invoiceitem.Unitpriceextax * 10)/100)+ invoiceitem.Unitpriceextax;
                                invoiceitem1.Linetotalinctax = invoiceitem.Quantity * invoiceitem1.Unitpriceinctax;
                                GetInvoiceItemRepository().Create(invoiceitem1);
                            }
                        }
                    }
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Invoice. Error: {0}", ex.Message));
                }
                return invoice;
            }
        }

        public void Update(Invoice invoice)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    Invoice invoice_db = GetInvoiceRepository().Get(invoice.Invoicenumber);
                    if (invoice.FormattedInvoicedate.ToString("dd/MM/yyyyy") != Convert.ToDateTime(invoice_db.Invoicedate.ToString()).ToString("dd/MM/yyyyy"))
                    {
                        invoice.Invoicedate = new LocalDateTime(invoice.FormattedInvoicedate.Year, invoice.FormattedInvoicedate.Month, invoice.FormattedInvoicedate.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
                    }
                    if (invoice.FormattedInvoicedate.ToString("dd/MM/yyyyy") == Convert.ToDateTime(invoice_db.Invoicedate.ToString()).ToString("dd/MM/yyyyy"))
                    {
                        invoice.Invoicedate = invoice_db.Invoicedate;
                    }
                        if (invoice.FormattedDuedate != null)
                    {
                        invoice.Duedate = LocalDateTime.FromDateTime(invoice.FormattedDuedate);
                    }
                    invoice.Issuedate = LocalDateTime.FromDateTime(DateTime.Now);

                    if (invoice.Invoicetotalinclgst == invoice.Paidamount)
                    {
                        invoice.Status = 1;
                    }
                    else
                    {
                        invoice.Status = 0;
                    }
                    invoice.Outstandingamount = invoice.Invoicetotalinclgst - invoice.Paidamount;
                    invoice.Currency = "$";
                    GetInvoiceRepository().Update(invoice);
                    if (invoice.invoiceItemList != null)
                    {
                        this._ctx.Database.ExecuteSqlRaw(string.Format("delete from invoiceitem where  invoicenumber ='{0}'", invoice.Invoicenumber ));
                        this._ctx.SaveChanges();
                        foreach (Invoiceitem invoiceitem in invoice.invoiceItemList)
                        {
                            Invoiceitem invoiceitem1 = new Invoiceitem();
                            if (invoiceitem.Itemcode != null)
                            {
                                invoiceitem1.Invoicenumber = invoice.Invoicenumber;
                                invoiceitem1.Linetype = invoiceitem.Linetype;
                                invoiceitem1.Itemcode = invoiceitem.Itemcode;
                                invoiceitem1.Itemdescription = invoiceitem.Itemdescription;
                                invoiceitem1.Unitpriceextax = invoiceitem.Unitpriceextax;
                                invoiceitem1.Quantity = invoiceitem.Quantity;
                                invoiceitem1.Linetotalextax = invoiceitem.Linetotalextax;
                                GetInvoiceItemRepository().Create(invoiceitem1);
                            }
                        }
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while Editing Invoice. Error: {0}", ex.Message));
                }
            }
        }

        public void DeleteSiteInvoice(string invoicenumber, int status)
        {
            GetInvoiceRepository().DeleteSiteInvoice(invoicenumber, status);
        }

        public void CreatePayment(Payment payment)
        {
            using (var transaction = this._ctx.Database.BeginTransaction())
            {
                try
                {
                    payment.Paymentdate = LocalDateTime.FromDateTime(payment.FormattedPaymentDate);
                    payment.Paidstatusrecordedby = null;
                    payment.Paidstatusrecordedon= null;                               
                    GetPaymentRepository().Create(payment);

                    if (payment.Recno != 0)
                    {
                        InvoicePayment invoicePayment = new InvoicePayment();
                        invoicePayment.PaymentRecno = payment.Recno;                    
                        invoicePayment.PaymentAmount = payment.Amount;
                        GetInvoicePaymentRepository().Create(invoicePayment);

                        //Invoice invoice = this._ctx.Invoices.AsNoTracking().FirstOrDefault(x => x.Invoicenumber == payment.InvoiceNumber);
                        //invoice.Paidamount = invoice.Paidamount + payment.Amount;
                        //if (invoice.Invoicetotalinclgst == invoice.Paidamount)
                        //{
                        //    invoice.Status = 1;
                        //}
                        //else
                        //{
                        //    invoice.Status = 0;
                        //}
                        //GetInvoiceRepository().UpdateInvoiceForPayment(invoice);
                    }
                   
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new ErrorMessageException(String.Format("Problem while creating Payment. Error: {0}", ex.Message));
                }
            }
        }

        public byte[] GetInvoiceReport(string invoicenumber)
        {
            return new InvoiceReport(this._ctx).ExecuteInvoicePdf(invoicenumber);
        }
        public byte[] GetInvoiceEmailAttachment(string invoicenumber)
        {
            return GetInvoiceRepository().GetInvoiceEmailAttachment(invoicenumber);
        }

        public byte[] DownloadInvoiceCSVData(DateTime fromDate, DateTime toDate)
        {
            return GetInvoiceRepository().DownloadInvoiceCSVData(fromDate, toDate);
        }
    }
}
