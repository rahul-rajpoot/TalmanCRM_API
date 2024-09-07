// See https://aka.ms/new-console-template for more information
using invoiceService;

Console.WriteLine("Hello, World!");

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
