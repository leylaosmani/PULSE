using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Healthcare.Models;
using System.Data.Entity;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Healthcare.Filters;

namespace Healthcare.Controllers
{

    public class PatientController : Controller
    {
        private HealthDBContext db = new HealthDBContext();

        // GET: Patient
        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        public ActionResult Index()
        {
            var patients = db.Patients.ToList();
            return View(patients);
        }

        // GET: Patient/Details/5
        [IfLoggedIn]
        public ActionResult Details(int id)
        {
            Patient patient = db.Patients.Find(id);
            if (patient == null)
            {
                return HttpNotFound();
            }
            return View(patient);
        }


        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        // GET: Patient/Create
        public ActionResult Create()
        {
            return View();
        }


        // POST: Patient/Create
        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Patient patient)
        {
            if (ModelState.IsValid)
            {
                db.Patients.Add(patient);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(patient);
        }



        // GET: Patient/Edit/5
        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Patient patient = db.Patients.Find(id);
            if (patient == null)
            {
                return HttpNotFound();
            }
            return View(patient);
        }

        // POST: Patient/Edit/5
        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Patient patient)
        {
            if (ModelState.IsValid)
            {
                db.Entry(patient).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(patient);
        }

        // GET: Patient/Delete/5
        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        public ActionResult Delete(int id)
        {
            Patient patient = db.Patients.Find(id);
            if (patient == null)
            {
                return HttpNotFound();
            }
            return View(patient);
        }

        // POST: Patient/Delete/5
        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Patient patient = db.Patients.Find(id);
            db.Patients.Remove(patient);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [IfLoggedIn]
        [AuthorizeRole(Role = "Doctor")]
        [HttpGet]
        public ActionResult Search(string query)
        {
            using (var context = new HealthDBContext())
            {
                var patients = context.Patients
                    .Where(p => p.FirstName.Contains(query) || p.LastName.Contains(query) || p.Phone.Contains(query))
                    .ToList();

                return PartialView("_PatientListPartial", patients);
            }
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Patient patient, string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword) || plainPassword.Length < 6)
                ModelState.AddModelError("plainPassword", "Password must be at least 6 characters long.");

            if (ModelState.IsValid)
            {
                using (var sha256 = SHA256.Create())
                {
                    var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainPassword));
                    patient.PasswordHash = Convert.ToBase64String(hashBytes);
                }

                db.Patients.Add(patient);
                db.SaveChanges();

                return RedirectToAction("RegisterSuccess", new { id = patient.Id });
            }

            return View(patient);
        }

        public ActionResult RegisterSuccess(int id)
        {
            var patient = db.Patients.Find(id);
            if (patient == null) return HttpNotFound();
            return View(patient);
        }

        // GET: Patient/Login
        public ActionResult Login()
        {
            if (Request.Cookies["UserInfo"] != null)
            {
                string email = Request.Cookies["UserInfo"]["UserEmail"];
                int id = int.Parse(Request.Cookies["UserInfo"]["UserId"]);

                var user = db.Patients.FirstOrDefault(p => p.Email == email && p.Id == id);
                if (user != null)
                {
                    Session["UserId"] = user.Id;
                    Session["UserEmail"] = user.Email;
                    Session["UserName"] = user.FirstName;
                    Session["UserRole"] = user.Role;

                    return RedirectToAction("LoginSuccess", new { id = user.Id });
                }
            }

            return View();
        }

        // POST: Patient/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Models.Login model, bool rememberMe = false)
        {
            if (ModelState.IsValid)
            {
                using (var sha256 = SHA256.Create())
                {
                    var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(model.Password));
                    string hashedPassword = Convert.ToBase64String(hash);

                    var user = db.Patients.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == hashedPassword);
                    if (user != null)
                    {
                        
                        if (rememberMe)
                        {
                            var cookie = new HttpCookie("UserInfo")
                            {
                                ["UserId"] = user.Id.ToString(),
                                ["UserEmail"] = user.Email,
                                ["UserName"] = user.FirstName,
                                ["UserRole"] = user.Role,
                                Expires = DateTime.Now.AddDays(30), 
                                HttpOnly = true, 
                                Secure = Request.IsSecureConnection 
                            };
                            Response.Cookies.Add(cookie); 
                        }
                        else
                        {
                            
                            Session["UserId"] = user.Id;
                            Session["UserEmail"] = user.Email;
                            Session["UserName"] = user.FirstName;
                            Session["UserRole"] = user.Role;
                        }

                        return RedirectToAction("LoginSuccess", new { id = user.Id });
                    }
                }

                ModelState.AddModelError("", "Invalid login attempt.");
            }

            return View(model);
        }

        // POST: Patient/LoginAjax
        [HttpPost]
        public JsonResult LoginAjax(Models.Login model, bool rememberMe = false)
        {
            if (ModelState.IsValid)
            {
                using (var sha256 = SHA256.Create())
                {
                    var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(model.Password));
                    string hashedPassword = Convert.ToBase64String(hash);

                    var user = db.Patients.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == hashedPassword);
                    if (user != null)
                    {
                        
                        if (rememberMe)
                        {
                            var cookie = new HttpCookie("UserInfo")
                            {
                                ["UserId"] = user.Id.ToString(),
                                ["UserEmail"] = user.Email,
                                ["UserName"] = user.FirstName,
                                ["UserRole"] = user.Role,
                                Expires = DateTime.Now.AddDays(30),
                                HttpOnly = true,
                                Secure = Request.IsSecureConnection 
                            };
                            Response.Cookies.Add(cookie);  
                        }
                        else
                        {
                            
                            Session["UserId"] = user.Id;
                            Session["UserEmail"] = user.Email;
                            Session["UserName"] = user.FirstName;
                            Session["UserRole"] = user.Role;
                        }

                        return Json(new
                        {
                            success = true,
                            redirectUrl = Url.Action("LoginSuccess", "Patient", new { id = user.Id })
                        });
                    }
                }
            }

            return Json(new { success = false, message = "Invalid email or password." });
        }

        // GET: Patient/LoginSuccess
        public ActionResult LoginSuccess(int id)
        {
            var patient = db.Patients.Find(id);
            if (patient == null) return HttpNotFound();
            return View(patient);
        }

        // Logout
        [IfLoggedIn]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

    }

}