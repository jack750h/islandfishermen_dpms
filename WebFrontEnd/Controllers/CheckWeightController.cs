using Microsoft.Reporting.WebForms;
using Model;
using Newtonsoft.Json;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Windows.Documents;

namespace WebFrontEnd.Controllers
{
    public class CheckWeightController : Controller
    {
        private readonly CheckWeightService service = new CheckWeightService();

        public ActionResult CheckWeight()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            CheckWeight(DateTime.Today);

            return View();
        }

        [HttpPost]
        public ActionResult CheckWeight(DateTime? date)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!date.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("ScaleWeight");
            }

            var selectedDate = date ?? DateTime.Now;
            var DataPoints = service.GetCheckWeightGraphData(selectedDate.ToString("yyyy-MM-dd"));

            DrawCheckWeightGraph(selectedDate, DataPoints);

            return View();
        }


        public ActionResult DrawCheckWeightGraph(DateTime? date, List<CheckWeight> summary)
        {
            var selectedDate = date ?? DateTime.Now;

            var dataset1Dict1 = summary
                .GroupBy(d => d.RecDateTime.ToString("HH:mm"))
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round(g.Average(d => d.TotalNet), 3) // average per minute
                );

            var labels = dataset1Dict1.Keys
                .OrderBy(x => x)
                .ToList();

            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict1);
            ViewBag.DateInitial = selectedDate.ToString("yyyy-MM-dd");

            return View();
        }
    }

}
