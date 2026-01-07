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
	public class ScaleWeightController: Controller
	{
        private readonly ScaleWeightService service = new ScaleWeightService();

        public ActionResult ScaleWeight()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            var startDateTime = DateTime.Today.Date; // Sets time to 00:00:00
            var endDateTime = DateTime.Today.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

            ScaleWeight(startDateTime, endDateTime);

            return View();
        }

        [HttpPost]
        public ActionResult ScaleWeight(DateTime? startDateTime, DateTime? endDateTime)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!startDateTime.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("ScaleWeight");
            }

            var start = (startDateTime ?? DateTime.Now).Date; // Sets time to 00:00:00
            var end = (endDateTime ?? DateTime.Now).Date.AddHours(23).AddMinutes(59).AddSeconds(59);

            var DataPoints = service.GetScaleWeightSummary2(startDateTime, endDateTime);

            DrawScaleWeightGraph2(startDateTime, endDateTime, DataPoints);

            return View();
        }

        private ReportViewer GenerateScaleWeightReport(string date, ScaleWeightSummary summary)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };
            List<ScaleWeightHourlyData> list = summary.HourlySummaries;


            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ScaleWeightReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ScaleWeight", service.GetScaleWeightListData()));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ScaleWeightByEmpl", service.GetScaleWeightDataByEmpl(date)));

            ReportParameter repDateTime = new ReportParameter("repDateTime", Convert.ToDateTime(date).ToString("dddd, MMMM dd, yyyy"));

            reportViewer.LocalReport.SetParameters(repDateTime);
            

            return reportViewer;
        }

        private ReportViewer GenerateScaleWeightReport2(DateTime? startDate, DateTime? endDate, ScaleWeightSummary summary)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };
            List<ScaleWeightHourlyData> list = summary.HourlySummaries;


            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ScaleWeightReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ScaleWeight", service.GetScaleWeightListData()));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ScaleWeightByEmpl", service.GetScaleWeightDataByEmpl2(startDate, endDate)));

            ReportParameter repDateTime = new ReportParameter("repDateTime", Convert.ToDateTime(startDate).ToString("dddd, MMMM dd, yyyy"));

            reportViewer.LocalReport.SetParameters(repDateTime);


            return reportViewer;
        }

        public ActionResult PlotScaleWeightGraph(DateTime? date)
        {
            var selectedDate = date ?? DateTime.Now;

            var DataPoints = service.GetScaleWeightGraphData(selectedDate.ToString("yyyy-MM-dd"));

            var dataset1Dict = DataPoints
                .ToDictionary(d => d.IntervalStart.ToString("HH:mm"), d => d.AvgNetWeight);


            var labels = DataPoints
                .Select(d => d.IntervalStart.ToString("HH:mm"))
                .OrderBy(x => x)
                .ToList();

            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict);
            ViewBag.DateInitial = selectedDate.ToString("yyyy-MM-dd");

            return View();
        }

        public ActionResult DrawScaleWeightGraph(DateTime? date, ScaleWeightSummary summary)
        {
            var selectedDate = date ?? DateTime.Now;
            ViewBag.ReportViewer = GenerateScaleWeightReport(selectedDate.ToString("yyyy-MM-dd"), summary);

            //Total and Average
            double grandTotal = 0;
            grandTotal = summary.GrandTotal.GrandTotalNetWeight;
            double avgTotal = 0.0;
            avgTotal = summary.GrandTotal.GrandAverageNetWeight;

                        ViewBag.GrandTotal = grandTotal;
            ViewBag.Average = avgTotal.ToString("F2");

            var dataset1Dict1 = summary.HourlySummaries
                .ToDictionary(d => d.HourStart.ToString("HH:mm"), d => d.TotalWeightPerHour);

            var dataset1Dict2 = summary.HourlySummaries
                .ToDictionary(d => d.HourStart.ToString("HH:mm"), d => d.AverageWeightPerHour);

            var labels = summary.HourlySummaries
                .Select(d => d.HourStart.ToString("HH:mm"))
                .OrderBy(x => x)
                .ToList();

            int totalMin = 0, totalMax = 0;
            double avgMin = 0, avgMax = 0;

            if (summary.HourlySummaries.Any())
            {
                totalMin = (int)summary.HourlySummaries.Min(x => x.TotalWeightPerHour);
                totalMax = (int)summary.HourlySummaries.Max(x => x.TotalWeightPerHour);
                avgMin = (int)summary.HourlySummaries.Min(x => x.AverageWeightPerHour);
                avgMax = (int)summary.HourlySummaries.Max(x => x.AverageWeightPerHour);
            }

            ViewBag.TotalMin = totalMin;
            ViewBag.TotalMax = totalMax;
            ViewBag.AvgMin = avgMin;
            ViewBag.AvgMax = avgMax;

            // Pass data as ViewBag to the view
            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict1);
            ViewBag.Dataset2 = JsonConvert.SerializeObject(dataset1Dict2);
            ViewBag.DateInitial = selectedDate.ToString("yyyy-MM-dd");

            return View();
        }


        public ActionResult DrawScaleWeightGraph2(DateTime? startDate, DateTime? endDate, ScaleWeightSummary summary)
        {

            ViewBag.ReportViewer = GenerateScaleWeightReport2(startDate, endDate, summary);

            //Total and Average
            double grandTotal = 0;
            grandTotal = summary.GrandTotal.GrandTotalNetWeight;
            double avgTotal = 0.0;
            avgTotal = summary.GrandTotal.GrandAverageNetWeight;

            ViewBag.GrandTotal = grandTotal;
            ViewBag.Average = avgTotal.ToString("F2");

            var dataset1Dict1 = summary.HourlySummaries
                .ToDictionary(d => d.HourStart.ToString("HH:mm"), d => d.TotalWeightPerHour);

            var dataset1Dict2 = summary.HourlySummaries
                .ToDictionary(d => d.HourStart.ToString("HH:mm"), d => d.AverageWeightPerHour);

            var labels = summary.HourlySummaries
                .Select(d => d.HourStart.ToString("HH:mm"))
                .OrderBy(x => x)
                .ToList();

            int totalMin = 0, totalMax = 0;
            double avgMin = 0, avgMax = 0;

            if (summary.HourlySummaries.Any())
            {
                totalMin = (int)summary.HourlySummaries.Min(x => x.TotalWeightPerHour);
                totalMax = (int)summary.HourlySummaries.Max(x => x.TotalWeightPerHour);
                avgMin = (int)summary.HourlySummaries.Min(x => x.AverageWeightPerHour);
                avgMax = (int)summary.HourlySummaries.Max(x => x.AverageWeightPerHour);
            }

            ViewBag.TotalMin = totalMin;
            ViewBag.TotalMax = totalMax;
            ViewBag.AvgMin = avgMin;
            ViewBag.AvgMax = avgMax;

            // Pass data as ViewBag to the view
            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict1);
            ViewBag.Dataset2 = JsonConvert.SerializeObject(dataset1Dict2);
            ViewBag.DateInitial = Convert.ToDateTime(startDate).ToString("dddd, MMMM dd, yyyy"); ;

            return View();
        }
    }

}
