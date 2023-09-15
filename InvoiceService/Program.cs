// See https://aka.ms/new-console-template for more information
namespace InvoiceService
{
    class Program
    {
        static void Main(string[] args)
        {
            SendInvoice invoiceService = new SendInvoice();
            invoiceService.ReadInvoice();
        }
    }
}