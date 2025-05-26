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
    // Controller responsible for managing temperature-related actions
    public class TemperatureController : Controller
    {
        // Instance of the service layer to interact with temperature-related data
        private readonly TemperatureService service = new TemperatureService();

        // GET: Temperature view with default date range (today)
        public ActionResult Temperature(int stationID)
        {
            // Check if user is logged in
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            // Pass temporary message to view if available
            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            // Pass selected station and default date range to view
            ViewBag.StationID = stationID;
            ViewBag.StartDate = DateTime.Today.ToString("yyyy-MM-dd");
            ViewBag.EndDate = DateTime.Today.ToString("yyyy-MM-dd");

            // Calls the POST version with today's date to preload data
            Temperature(DateTime.Today, DateTime.Today);

            return View();
        }

        // POST: Generates report based on selected date range
        [HttpPost]
        public ActionResult Temperature(DateTime? start_date, DateTime? end_date)
        {
            // Check if user is logged in
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            // Validate if both dates are provided
            if (!start_date.HasValue || !end_date.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("Temperature");
            }

            // Prevent selection of future dates
            if (start_date.Value > DateTime.Today || end_date.Value > DateTime.Today)
            {
                TempData["Msg"] = "The selected date cannot be in the future!";
                return RedirectToAction("Temperature");
            }

            // Fallback to current date if null (shouldn’t occur due to prior checks)
            var selectedStartDate = start_date ?? DateTime.Now;
            var selectedEndDate = end_date ?? DateTime.Now;

            // Fetch temperature data between date range
            var DataPoints = service.GetTemperatures(
                selectedStartDate.ToString("yyyy-MM-dd"),
                selectedEndDate.ToString("yyyy-MM-dd")
            );

            // Generate the RDLC report and pass it to the view
            ViewBag.ReportViewer = GenerateTemperatureReport(
                selectedStartDate.ToString(),
                selectedEndDate.ToString(),
                DataPoints
            );

            return View();
        }

        // Helper method to generate a ReportViewer for the temperature report
        private ReportViewer GenerateTemperatureReport(string start, string end, List<Temperature> data)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local, // Process locally
                AsyncRendering = false,                // Disable async rendering for better compatibility
                SizeToReportContent = true             // Auto-fit content
            };

            // Path to the RDLC report file
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\TemperatureReport.rdlc";

            // Add the temperature data as a data source
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Temperatures", data));

            // Define and set report parameters for display
            ReportParameter startDate = new ReportParameter("startDate", Convert.ToDateTime(start).ToString("dddd, MMMM dd, yyyy"));
            ReportParameter endDate = new ReportParameter("endDate", Convert.ToDateTime(end).ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(startDate);
            reportViewer.LocalReport.SetParameters(endDate);

            return reportViewer;
        }

        #region Downing

        // GET: View that displays real-time/downing temperature gauges
        public ActionResult DowningTemperature()
        {
            // Check if user is logged in
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            // Pass temporary message if available
            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            // Fetch and pass station temperature information to view (e.g., for gauges)
            ViewBag.Gauges = service.GetStationTemperatures();

            return View();
        }

        // GET: Return JSON result of historical temperature data for a specific port
        [HttpGet]
        public JsonResult GetTemperatureHistoryByPort(int port)
        {
            try
            {
                // Retrieve temperature readings for the current date and specific port
                var DataPoints = service.GetTemperatureByPort(DateTime.Now.ToString("yyyy-MM-dd"), port);

                // Create dictionary of time-label and corresponding reading
                var dataset1Dict = DataPoints
                    .ToDictionary(d => d.RecDateTime.ToString("HH:mm"), d => d.Reading);

                // Create a sorted list of timestamps
                var labels = DataPoints
                    .Select(d => d.RecDateTime.ToString("HH:mm"))
                    .OrderBy(x => x)
                    .ToList();

                // Structure JSON response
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
                // Return error in JSON format
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Downing
    }
}
