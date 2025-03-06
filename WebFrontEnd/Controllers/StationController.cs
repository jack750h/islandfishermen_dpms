using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class StationController : Controller
    {
        private readonly StationService service = new StationService();
        private readonly AlertService alertService = new AlertService();

        public ActionResult ListStations(string sortOrder = null)
        {
            Session["Redirect"] = "List";

            // Get the data from your service
            var stations = service.GetStationsForPlantMap();

            // Set up sort parameters
            ViewBag.IDSortParm = String.IsNullOrEmpty(sortOrder) ? "id_desc" : "";
            ViewBag.NameSortParm = sortOrder == "name" ? "name_desc" : "name";
            ViewBag.TempSortParm = sortOrder == "temp" ? "temp_desc" : "temp";
            ViewBag.EnabledSortParm = sortOrder == "enabled" ? "enabled_desc" : "enabled";

            // Apply sorting
            switch (sortOrder)
            {
                case "id_desc":
                    stations = stations.OrderByDescending(s => s.StationID).ToList();
                    break;
                case "name":
                    stations = stations.OrderBy(s => s.EnglishName).ToList();
                    break;
                case "name_desc":
                    stations = stations.OrderByDescending(s => s.EnglishName).ToList();
                    break;
                case "temp":
                    stations = stations.OrderBy(s => s.Temp).ToList();
                    break;
                case "temp_desc":
                    stations = stations.OrderByDescending(s => s.Temp).ToList();
                    break;
                case "enabled":
                    stations = stations.OrderBy(s => s.Enabled).ToList();
                    break;
                case "enabled_desc":
                    stations = stations.OrderByDescending(s => s.Enabled).ToList();
                    break;
                default:
                    stations = stations.OrderBy(s => s.StationID).ToList();
                    break;
            }

            return View(stations);
        }

        public ActionResult EditStation(int stationID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            string redirect = Session["Redirect"].ToString();
            Session["Redirect"] = redirect;
            ViewBag.Redirect = redirect;
            ViewBag.StationTypes = service.GetStationTypes();
            ViewBag.Groups = alertService.GetGroups();
            ViewBag.Temp = service.GetCurrentTemp(stationID);

            return View(service.GetStation(stationID));
        }

        [HttpPost]
        public ActionResult EditStation(Station info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            string redirect = Session["Redirect"].ToString();
            Session["Redirect"] = redirect;
            ViewBag.Redirect = redirect;
            ViewBag.StationTypes = service.GetStationTypes();
            ViewBag.Groups = alertService.GetGroups();
            ViewBag.Temp = service.GetCurrentTemp(info.StationID);

            if (string.IsNullOrEmpty(info.FrenchName) || string.IsNullOrWhiteSpace(info.FrenchName) || info.FrenchName.Length > 100)
            {
                ViewBag.Msg = "French Name is required and cannot be more than 100 characters.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.EnglishName) || string.IsNullOrWhiteSpace(info.EnglishName) || info.EnglishName.Length > 100)
            {
                ViewBag.Msg = "English Name is required and cannot be more than 100 characters.";
                return View(info);
            }
            if (!service.EditStation(info))
            {
                ViewBag.Msg = "There was a problem editing that station, please try again or contact your system administrator!";
                return View(info);
            }

            if (redirect == "Map")
                return RedirectToAction("PlantMap", "Home");
            else
                return RedirectToAction("ListStations");
        }

        public ActionResult EnableDisableStation(int stationID, bool value)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            string redirect = Session["Redirect"].ToString();
            Session["Redirect"] = redirect;
            ViewBag.Redirect = redirect;

            service.EnableDisableStation(stationID, value);

            return RedirectToAction("EditStation", new { stationID });
        }

        public ActionResult EnableDisableAlert(int stationID, bool value)
        {
            service.EnableDisableAlert(stationID, value);

            if (Session["Username"] == null)
                return RedirectToAction("AlertSilenced");
            else
                return RedirectToAction("ListStations");
        }

        public ActionResult AlertSilenced()
        {
            return View();
        }
    }
}