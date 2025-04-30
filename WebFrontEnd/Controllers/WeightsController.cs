using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
	public class WeightsController: Controller
    {
        public ActionResult Weights()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.Username = Session["Username"];
            ViewBag.LastLoggedIn = Session["LastLoggedIn"];

            return View();
        }
    }
}