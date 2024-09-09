// See https://aka.ms/new-console-template for more information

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
