using Healthcare.Filters;
using Healthcare.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Healthcare.Controllers
{
    public class AvailabilityController : Controller
    {
        private HealthDBContext db = new HealthDBContext();
        // GET: Availability
        public AvailabilityController()
        {
            db = new HealthDBContext();
        }
        public AvailabilityController(HealthDBContext context)
        {
            db = context;
        }
        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        public ActionResult Create()
        {
            return View();
        }

        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Availability availability)
        {
            if (ModelState.IsValid)
            {
                db.Availabilities.Add(availability);
                db.SaveChanges();
                return RedirectToAction("Success");
            }
            return View(availability);
        }

        public ActionResult Success()
        {
            return View();
        }
    
}
}