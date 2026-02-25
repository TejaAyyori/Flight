using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Flight.Models;

namespace Flight.Controllers
{
    public class HomeController : Controller
    {
        private FlightContext context;

        public HomeController(FlightContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            var flights = context.Flights
                .Include(f => f.FromCity)
                .Include(f => f.ToCity)
                .OrderBy(f => f.Date)
                .ToList();

            return View(flights);
        }
    }
}