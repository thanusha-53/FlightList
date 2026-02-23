using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Flights.Models;

namespace Flights.Controllers
{
    public class FlightController : Controller
    {
        private FlightContext context { get; set; }

        public FlightController(FlightContext ctx) => context = ctx;

        // =======================
        // ADD (GET)
        // =======================
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            LoadCities();
            return View("Edit", new Flight());
        }

        // =======================
        // EDIT (GET)
        // =======================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            LoadCities();

            var flight = context.Flights.Find(id);
            return View(flight);
        }

        // =======================
        // EDIT (POST)  (Handles Add + Edit)
        // =======================
        [HttpPost]
        public IActionResult Edit(Flight flight)
        {
            if (ModelState.IsValid)
            {
                if (flight.FlightId == 0)
                    context.Flights.Add(flight);
                else
                    context.Flights.Update(flight);

                context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Action = (flight.FlightId == 0) ? "Add" : "Edit";
                LoadCities(); // reload dropdown on validation error
                return View(flight);
            }
        }

        // =======================
        // DELETE (GET)
        // =======================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var flight = context.Flights.Find(id);
            return View(flight);
        }

        // =======================
        // DELETE (POST)
        // =======================
        [HttpPost]
        public IActionResult Delete(Flight flight)
        {
            context.Flights.Remove(flight);
            context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        // =======================
        // LOAD CITY DROPDOWN
        // =======================
        private void LoadCities()
        {
            ViewBag.Cities = new SelectList(new[]
            {
                "Chicago",
                "New York",
                "Dubai",
                "London",
                "Hong Kong",
                "San Francisco"
            });
        }
    }
}