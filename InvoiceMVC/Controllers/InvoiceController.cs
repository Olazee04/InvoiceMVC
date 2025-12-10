using InvoiceMVC.Models;
using InvoiceMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceMVC.Controllers
{
    public class InvoicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10; // Fixed page size since selector is removed

        public InvoicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Invoices
        public IActionResult Index(string? search, int pageNumber = 1)
        {
            var query = _context.Invoices.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(i =>
                    i.Number.Contains(search) ||
                    i.ClientName.Contains(search));
            }

            var totalItems = query.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var invoices = query
                .OrderByDescending(i => i.Id)
                .Skip((pageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            var vm = new InvoiceIndexVM
            {
                Invoices = invoices,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                Search = search
            };

            return View(vm);
        }

        // GET: /Invoices/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Invoices/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InvoiceDto invoiceDto)
        {
            if (!ModelState.IsValid)
                return View(invoiceDto);

            var invoice = new Invoice
            {
                Number = invoiceDto.Number,
                Status = invoiceDto.Status,
                IssueDate = invoiceDto.IssueDate,
                DueDate = invoiceDto.DueDate,
                Service = invoiceDto.Service,
                UnitPrice = invoiceDto.UnitPrice,
                Quantity = invoiceDto.Quantity,
                ClientName = invoiceDto.ClientName,
                Email = invoiceDto.Email,
                Phone = invoiceDto.Phone,
                Address = invoiceDto.Address ?? ""
            };

            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Invoices/Edit/{id}
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice == null)
                return RedirectToAction(nameof(Index));

            var invoiceDto = new InvoiceDto
            {
                Number = invoice.Number,
                Status = invoice.Status,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,
                Service = invoice.Service,
                UnitPrice = invoice.UnitPrice,
                Quantity = invoice.Quantity,
                ClientName = invoice.ClientName,
                Email = invoice.Email,
                Phone = invoice.Phone,
                Address = invoice.Address
            };

            ViewBag.InvoiceId = invoice.Id;

            return View(invoiceDto);
        }

        // POST: /Invoices/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, InvoiceDto invoiceDto)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice == null)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
                return View(invoiceDto);

            invoice.Number = invoiceDto.Number;
            invoice.Status = invoiceDto.Status;
            invoice.IssueDate = invoiceDto.IssueDate;
            invoice.DueDate = invoiceDto.DueDate;
            invoice.Service = invoiceDto.Service;
            invoice.UnitPrice = invoiceDto.UnitPrice;
            invoice.Quantity = invoiceDto.Quantity;
            invoice.ClientName = invoiceDto.ClientName;
            invoice.Email = invoiceDto.Email;
            invoice.Phone = invoiceDto.Phone;
            invoice.Address = invoiceDto.Address ?? "";

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // POST: /Invoices/DeleteConfirmed/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice != null)
            {
                _context.Invoices.Remove(invoice);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
