using System.Diagnostics;
using CustomerMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace CustomerMVC.Controllers
{
    public class CustomersController : Controller
    {
        private readonly CustomerDbContext _db;

        public CustomersController(CustomerDbContext db)
        {
            _db = db;
        }

        // ------------------- INDEX -------------------
        public IActionResult Index()
        {
            var customers = _db.GetAllCustomers();
            return View(customers);
        }

        // ------------------- CREATE -------------------
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Countries = _db.GetCountries();
            ViewBag.States = new List<State>();  // reset
            ViewBag.Cities = new List<City>();   // reset
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _db.InsertCustomer(customer);
                TempData["SuccessMessage"] = "Customer created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Countries = _db.GetCountries();
            ViewBag.States = new List<State>();
            ViewBag.Cities = new List<City>();
            return View(customer);
        }

        // ------------------- EDIT -------------------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var customer = _db.GetAllCustomers().FirstOrDefault(c => c.CustomerId == id);
            if (customer == null) return NotFound();

            ViewBag.Countries = _db.GetCountries();
            ViewBag.States = _db.GetStatesByCountry(customer.CountryId);
            ViewBag.Cities = _db.GetCitiesByState(customer.StateId);

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _db.UpdateCustomer(customer);
                TempData["SuccessMessage"] = "Customer updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Countries = _db.GetCountries();
            ViewBag.States = _db.GetStatesByCountry(customer.CountryId);
            ViewBag.Cities = _db.GetCitiesByState(customer.StateId);
            return View(customer);
        }

        // ------------------- DELETE -------------------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var customer = _db.GetAllCustomers().FirstOrDefault(c => c.CustomerId == id);
            if (customer == null) return NotFound();

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _db.DeleteCustomer(id);
            TempData["SuccessMessage"] = "Customer deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // ------------------- DROPDOWNS (AJAX) -------------------
        [HttpGet]
        public JsonResult GetStates(int countryId)
        {
            var states = _db.GetStatesByCountry(countryId);
            return Json(states);
        }

        [HttpGet]
        public JsonResult GetCities(int stateId)
        {
            var cities = _db.GetCitiesByState(stateId);
            return Json(cities);
        }
    }
}