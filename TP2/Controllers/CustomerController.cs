using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP2.Data;
using TP2.Models;

namespace TP2.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CustomerController(ApplicationDbContext db)
        {
            _db = db;
        }

        //  INDEX — shows all customers + their membership discount
        public IActionResult Index()
        {
            var customers = _db.Customers
                .Include(c => c.MembershipType)
                .ToList();

            return View(customers);
        }

        //  CREATE — GET (show form)
        public IActionResult Create()
        {
            ViewBag.MembershipTypes = new SelectList(_db.MembershipTypes, "Id", "DiscountRate");
            return View();
        }

        //  CREATE — POST (save customer)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                _db.Customers.Add(customer);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MembershipTypes = new SelectList(_db.MembershipTypes, "Id", "DiscountRate", customer.MembershipTypeId);
            return View(customer);
        }
        
        //DELETE — GET (confirmation page)
        public IActionResult Delete(int id)
        {
            var customer = _db.Customers
                .Include(c => c.MembershipType)
                .FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var customer = _db.Customers.Find(id);
            if (customer == null)
            {
                return NotFound();
            }
            _db.Customers.Remove(customer);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        
        public IActionResult Details(int id)
        {
            var customer = _db.Customers
                .Include(c => c.MembershipType)
                .FirstOrDefault(c => c.Id == id);

            if (customer == null)
                return NotFound();

            return View(customer);
        }
        
        public IActionResult Edit(int id)
        {
            var customer = _db.Customers.Find(id);

            if (customer == null)
                return NotFound();

            ViewBag.MembershipTypes = new SelectList(_db.MembershipTypes, "Id", "DiscountRate", customer.MembershipTypeId);

            return View(customer);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.MembershipTypes = new SelectList(_db.MembershipTypes, "Id", "DiscountRate", customer.MembershipTypeId);
                return View(customer);
            }

            _db.Customers.Update(customer);
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        
        
    }
}