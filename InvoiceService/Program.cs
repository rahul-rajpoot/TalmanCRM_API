// See https://aka.ms/new-console-template for more information
namespace InvoiceService
{
    class Program
    {
        static void Main(string[] args)
        {
            CreateInvoiceService invoiceService = new CreateInvoiceService();
            invoiceService.onCreateInvoiceService();
        }
    }
}