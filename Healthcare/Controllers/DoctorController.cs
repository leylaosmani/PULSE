using Healthcare.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Healthcare.Filters;
namespace Healthcare.Controllers
{
    public class DoctorController : Controller
    {
        private HealthDBContext db = new HealthDBContext();

        // GET: Doctor
        public ActionResult Index()
        {
            var doctors = db.Doctors.ToList();
            return View(doctors);
        }
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var doctor = db.Doctors.Find(id);
            if (doctor == null)
                return HttpNotFound();

            return View(doctor);
        }

        // GET: Doctor/Search?query=smith
        [HttpGet]
        public ActionResult Search(string query)
        {
            var results = db.Doctors
                .Where(d => d.FullName.Contains(query) ||
                            d.Email.Contains(query) ||
                            d.Specialization.Contains(query))
                .ToList();

            return PartialView("_DoctorListPartial", results); // create this partial view
        }
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Doctor doctor, string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword) || plainPassword.Length < 6)
                ModelState.AddModelError("plainPassword", "Password must be at least 6 characters long.");

            if (ModelState.IsValid)
            {
                using (var sha256 = SHA256.Create())
                {
                    var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainPassword));
                    doctor.PasswordHash = Convert.ToBase64String(hashBytes);
                }

                db.Doctors.Add(doctor);
                db.SaveChanges();

                return RedirectToAction("RegisterSuccess", new { id = doctor.DoctorId });
            }

            return View(doctor);
        }

        public ActionResult RegisterSuccess(int id)
        {
            var doctor = db.Doctors.Find(id);
            if (doctor == null) return HttpNotFound();
            return View(doctor);
        }

        // GET: Doctor/Login
        public ActionResult Login()
        {
            if (Request.Cookies["UserInfo"] != null)
            {
                string userEmail = Request.Cookies["UserInfo"]["UserEmail"];
                int userId = int.Parse(Request.Cookies["UserInfo"]["UserId"]);

                var user = db.Doctors.FirstOrDefault(d => d.Email == userEmail && d.DoctorId == userId);
                if (user != null)
                {
                    // Set session
                    Session["UserId"] = user.DoctorId;
                    Session["UserEmail"] = user.Email;
                    Session["UserName"] = user.FullName;
                    Session["UserRole"] = user.Role;

                    return RedirectToAction("LoginSuccess", new { id = user.DoctorId });
                }
            }

            return View();
        }

        // POST: Doctor/Login (for regular POST form submission)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Models.Login model, bool rememberMe = false)
        {
            if (ModelState.IsValid)
            {
                using (var sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(model.Password));
                    string hashedPassword = Convert.ToBase64String(hashBytes);

                    var user = db.Doctors.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == hashedPassword);

                    if (user != null)
                    {
                       
                        if (rememberMe)
                        {
                            var cookie = new HttpCookie("UserInfo")
                            {
                                ["UserId"] = user.DoctorId.ToString(),
                                ["UserEmail"] = user.Email,
                                ["UserName"] = user.FullName,
                                ["UserRole"] = user.Role.ToString(),
                                Expires = DateTime.Now.AddDays(30), 
                                HttpOnly = true, 
                                Secure = Request.IsSecureConnection 
                            };
                            Response.Cookies.Add(cookie);  
                        }
                        else
                        {
                            
                            Session["UserId"] = user.DoctorId;
                            Session["UserEmail"] = user.Email;
                            Session["UserName"] = user.FullName;
                            Session["UserRole"] = user.Role;
                        }

                        return RedirectToAction("LoginSuccess", new { id = user.DoctorId });
                    }
                }
                ModelState.AddModelError("", "Invalid login attempt.");
            }

            return View(model);
        }

        // POST: Doctor/LoginAjax
        [HttpPost]
        public JsonResult LoginAjax(Models.Login model, bool rememberMe = false)
        {
            if (ModelState.IsValid)
            {
                using (var sha256 = SHA256.Create())
                {
                    var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(model.Password));
                    var hashedPassword = Convert.ToBase64String(hash);

                    var user = db.Doctors.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == hashedPassword);

                    if (user != null)
                    {
                        
                        if (rememberMe)
                        {
                            var cookie = new HttpCookie("UserInfo")
                            {
                                ["UserId"] = user.DoctorId.ToString(),
                                ["UserEmail"] = user.Email,
                                ["UserName"] = user.FullName,
                                ["UserRole"] = user.Role.ToString(),
                                Expires = DateTime.Now.AddDays(30), 
                                HttpOnly = true, 
                                Secure = Request.IsSecureConnection 
                            };
                            Response.Cookies.Add(cookie);  
                        }
                        else
                        {
                            
                            Session["UserId"] = user.DoctorId;
                            Session["UserEmail"] = user.Email;
                            Session["UserName"] = user.FullName;
                            Session["UserRole"] = user.Role;
                        }

                        return Json(new
                        {
                            success = true,
                            redirectUrl = Url.Action("LoginSuccess", "Doctor", new { id = user.DoctorId })
                        });
                    }
                }
            }

            return Json(new { success = false, message = "Invalid email or password." });
        }

        // GET: Doctor/LoginSuccess
        public ActionResult LoginSuccess(int id)
        {
            var doctor = db.Doctors.Find(id);
            if (doctor == null) return HttpNotFound();
            return View(doctor);
        }
        [IfLoggedIn]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}