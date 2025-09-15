using Healthcare.Filters;
using Healthcare.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Healthcare.Controllers
{
    public class AppointmentController : Controller
    {
        private HealthDBContext db = new HealthDBContext();
        public AppointmentController()
        {
            db = new HealthDBContext();
        }
        public AppointmentController(HealthDBContext context)
        {
            db = context;
        }
        [IfLoggedIn]
        public ActionResult Create()
        {
            return View();
        }
        [IfLoggedIn]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                db.Appointments.Add(appointment);
                db.SaveChanges();
                return RedirectToAction("Success");
            }
            return View(appointment);
        }

        public ActionResult Success()
        {
            return View();
        }
    }
}