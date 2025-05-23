using Microsoft.Reporting.WebForms;
using Model;
using Newtonsoft.Json;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Web.Http.Results;

namespace WebFrontEnd.Controllers
{
    public class TemperatureController : Controller
    {
        private readonly TemperatureService service = new TemperatureService();

        public ActionResult Temperature(int stationID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            ViewBag.StationID = stationID;
            ViewBag.StartDate = DateTime.Today.ToString("yyyy-MM-dd");
            ViewBag.EndDate = DateTime.Today.ToString("yyyy-MM-dd");

            Temperature(DateTime.Today, DateTime.Today);
            return View();
        }

        [HttpPost]
        public ActionResult Temperature(DateTime? start_date, DateTime? end_date)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!start_date.HasValue || !end_date.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("Temperature");
            }
            if (start_date.Value > DateTime.Today || end_date.Value > DateTime.Today)
            {
                TempData["Msg"] = "The selected date cannot be in the future!";
                return RedirectToAction("Temperature");
            }

            var selectedStartDate = start_date ?? DateTime.Now;
            var selectedEndDate = end_date ?? DateTime.Now;
            var DataPoints = service.GetTemperatures(selectedStartDate.ToString("yyyy-MM-dd"), selectedEndDate.ToString("yyyy-MM-dd"));

            ViewBag.ReportViewer = GenerateTemperatureReport(selectedStartDate.ToString(), selectedEndDate.ToString(), DataPoints);

            return View();
        }

        private ReportViewer GenerateTemperatureReport(string start, string end, List<Temperature> data)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\TemperatureReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Temperatures", data));
            ReportParameter startDate = new ReportParameter("startDate", Convert.ToDateTime(start).ToString("dddd, MMMM dd, yyyy"));
            ReportParameter endDate = new ReportParameter("endDate", Convert.ToDateTime(end).ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(startDate);
            reportViewer.LocalReport.SetParameters(endDate);

            return reportViewer;
        }

        #region Downing

        public ActionResult DowningTemperature()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            ViewBag.Gauges = service.GetStationTemperatures();


            return View();
        }

        [HttpGet]
        public JsonResult GetTemperatureHistoryByPort(int port)
        {
            try
            {
                var DataPoints = service.GetTemperatureByPort(DateTime.Now.ToString("yyyy-MM-dd"), port);

                var dataset1Dict = DataPoints
                    .ToDictionary(d => d.RecDateTime.ToString("HH:mm"), d => d.Reading);


                var labels = DataPoints
                    .Select(d => d.RecDateTime.ToString("HH:mm"))
                    .OrderBy(x => x)
                    .ToList();

                var data = new
                {
                    timestamps = labels,
                    readings = dataset1Dict,
                    port = port
                };
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Downing

    }
}