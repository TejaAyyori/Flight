using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Flight.Models;

namespace Flight.Controllers
{
    public class FlightController : Controller
    {
        private readonly FlightContext context;

        public FlightController(FlightContext ctx)
        {
            context = ctx;
        }

        private SelectList GetCities()
        {
            return new SelectList(
                context.Cities.OrderBy(c => c.Name).ToList(),
                "CityId",
                "Name"
            );
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            ViewBag.Cities = GetCities();
            return View("Edit", new FlightInfo());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            ViewBag.Cities = GetCities();
            var flight = context.Flights.Find(id);
            return View(flight);
        }

        [HttpPost]
        public IActionResult Edit(FlightInfo flight)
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

            ViewBag.Action = (flight.FlightId == 0) ? "Add" : "Edit";
            ViewBag.Cities = GetCities();
            return View(flight);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var flight = context.Flights.Find(id);
            return View(flight);
        }

        [HttpPost]
        public IActionResult Delete(FlightInfo flight)
        {
            context.Flights.Remove(flight);
            context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}