using FlightBookingMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FlightBookingMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var flights = new List<Flight>
            {
                new Flight
                {
                    Id = 1,
                    From = "Istanbul",
                    To = "London",
                    DepartureTime = DateTime.Now.AddHours(2),
                    ArrivalTime = DateTime.Now.AddHours(6),
                    Price = 2500,
                    AvailableSeats = 15
                },

                new Flight
                {
                    Id = 2,
                    From = "Istanbul",
                    To = "Paris",
                    DepartureTime = DateTime.Now.AddHours(3),
                    ArrivalTime = DateTime.Now.AddHours(6),
                    Price = 3200,
                    AvailableSeats = 8
                },

                new Flight
                {
                    Id = 3,
                    From = "Ankara",
                    To = "Berlin",
                    DepartureTime = DateTime.Now.AddHours(5),
                    ArrivalTime = DateTime.Now.AddHours(8),
                    Price = 2800,
                    AvailableSeats = 20
                }
            };

            return View(flights);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
        public IActionResult CorporateClub()
        {
            return View();
        }

        public IActionResult MilesSmiles()
        {
            return View();
        }
        [HttpGet]
        public IActionResult SearchFlights(
    string from,
    string to,
    DateTime departureDate,
    int passengers = 1)
        {
            var flights = new List<Flight>
    {
        new Flight
        {
            Id = 1,
            From = "Istanbul",
            To = "Trabzon",
            DepartureTime = departureDate.AddHours(9),
            ArrivalTime = departureDate.AddHours(10.5),
            Price = 2500,
            AvailableSeats = 20
        },
        new Flight
        {
            Id = 2,
            From = "Istanbul",
            To = "Trabzon",
            DepartureTime = departureDate.AddHours(14),
            ArrivalTime = departureDate.AddHours(15.5),
            Price = 3200,
            AvailableSeats = 15
        },
        new Flight
        {
            Id = 3,
            From = "Ankara",
            To = "Trabzon",
            DepartureTime = departureDate.AddHours(11),
            ArrivalTime = departureDate.AddHours(12.5),
            Price = 2200,
            AvailableSeats = 25
        }
    };

            var result = flights
                .Where(x =>
                    x.From.Equals(from, StringComparison.OrdinalIgnoreCase) &&
                    x.To.Equals(to, StringComparison.OrdinalIgnoreCase) &&
                    x.AvailableSeats >= passengers)
                .ToList();

            return View("SearchFlights", result);
        }
        public IActionResult BookFlight(int id)
        {
          

            var flight = new Flight
            {
                Id = id,
                From = "Ankara",
                To = "Trabzon",
                DepartureTime = DateTime.Now.AddHours(11),
                ArrivalTime = DateTime.Now.AddHours(12.5),
                Price = 2200,
                AvailableSeats = 25
            };

            return View(flight);
        }
        [HttpPost]
        public IActionResult ConfirmBooking(int id)
        {
            return Content("Flight booking confirmed successfully!");
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)] 
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}