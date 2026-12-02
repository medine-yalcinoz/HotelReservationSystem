using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HotelReservationSystem.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Customer
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Reservations()
        {
            return View();
        }

        public ActionResult CreateReservation()
        {
            return View();
        }

        public ActionResult Profile()
        {
            return View();
        }
    }
}