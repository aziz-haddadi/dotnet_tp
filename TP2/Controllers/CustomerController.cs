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

        public IActionResult Index(string? name, bool? isSubscribed, int? membershipTypeId)
        {
            var query = _db.Customers.Include(c => c.MembershipType).AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(c => c.Name != null && c.Name.Contains(name));
            }

            if (isSubscribed.HasValue)
            {
                query = query.Where(c => c.IsSubscribed == isSubscribed.Value);
            }

            if (membershipTypeId.HasValue && membershipTypeId.Value > 0)
            {
                query = query.Where(c => c.MembershipTypeId == membershipTypeId.Value);
            }

            var customers = query.ToList();

            // Populate filter dropdowns
            ViewBag.MembershipTypes = new SelectList(_db.MembershipTypes, "Id", "DiscountRate", membershipTypeId);
            ViewBag.FilterName = name;
            ViewBag.FilterIsSubscribed = isSubscribed;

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