using System.Collections.Generic;

namespace InvoiceMVC.Models
{
    public class InvoiceIndexVM
    {
        public List<Invoice> Invoices { get; set; } = new List<Invoice>();

        // Pagination
        public int PageNumber { get; set; } = 1;
        public int TotalPages { get; set; } = 1;

        // Search
        public string? Search { get; set; }
    }
}
