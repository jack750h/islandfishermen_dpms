using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace WebFrontEnd.Controllers
{
    public class HomeController : Controller
    {

        private readonly StationService service = new StationService();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            ViewBag.Username = Session["Username"];
            ViewBag.LastLoggedIn = Session["LastLoggedIn"];

            return View();
        }

        public ActionResult Setup()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View();
        }

        public ActionResult PlantMap()
        {
            Session["Redirect"] = "Map";
            return View(service.GetStationsForPlantMap());
            
        }

        public ActionResult PlantMapDashboard()
        {
            return View();
        }

        public ActionResult ScaleWeightCount()
        {
            Session["Redirect"] = "ScaleWeightCount";
            return View();
        }

        public ActionResult Baader()
        {
            Session["Redirect"] = "Baader";
            return View();
        }

        //public ActionResult FOs()
        //{
        //    if (Session["Username"] == null || (bool)Session["DPMSHomeRead"] == false)
        //        return RedirectToAction("NoPermission", "Login");

        //    return View(Tuple.Create(service.GetFOs(), service.GetFOs_Errors()));
        //}
    }
}