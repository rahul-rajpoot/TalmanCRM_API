using DAOTeir.Framework.Utils;
using EntityModel.Models;
using DAOTier.ListEnvelopes;
using DAOTier.ListHelpers;

namespace DAOTeir.Repository
{
    public class InvoiceItemRepository
    {
        private localdbContext _ctx;

        public InvoiceItemRepository(localdbContext ctx)
        {
            this._ctx = ctx;
        }
        
        public InvoiceItem Create(InvoiceItem invoiceItem)
        {
            this._ctx.InvoiceItems.Add(invoiceItem);
            this._ctx.SaveChanges();
            return invoiceItem;
        }
        public void Update(InvoiceItem invoiceItem)
        {
            this._ctx.InvoiceItems.Update(invoiceItem);
            this._ctx.SaveChanges();
        }
        public List<InvoiceItem> GetListByInvoiceNumber(string invoiceNumber)
        {
            List<InvoiceItem> invoiceItems=this._ctx.InvoiceItems.Where(x=>x.InvoiceNumber.Equals(invoiceNumber)).ToList();
            return invoiceItems;
        }
    }
}
