using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Healthcare.Filters
{
    public class IfLoggedInAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var session = filterContext.HttpContext.Session;

            if (session["UserId"] == null || session["UserEmail"] == null || session["UserRole"] == null)
            {
                string userRole = session["UserRole"]?.ToString();

                if (userRole == "Doctor")
                {
                    filterContext.Result = new RedirectResult("~/Doctor/Login");
                }
                else if (userRole == "Patient")
                {
                    filterContext.Result = new RedirectResult("~/Patient/Login");
                }
                else
                {
                    filterContext.Result = new RedirectResult("~/Home/Index");
                }
            }
        }
    }
}