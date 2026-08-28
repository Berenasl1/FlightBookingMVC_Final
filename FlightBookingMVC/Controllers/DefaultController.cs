using Microsoft.AspNetCore.Mvc;
using FlightBookingMVC.Models;

namespace FlightBookingMVC.Controllers
{
    public class DefaultController : Controller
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
                    ArrivalTime = DateTime.Now.AddHours(6.5),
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
    }
}