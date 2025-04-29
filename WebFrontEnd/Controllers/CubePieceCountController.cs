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

namespace WebFrontEnd.Controllers
{
    public class CubePieceCountController : Controller
    {
        private readonly CubePieceCountService service = new CubePieceCountService();

        public ActionResult CubePieceCount()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            
            CubePieceCount(DateTime.Today, DateTime.Today);

            return View();
        } 

        [HttpPost]
        public ActionResult CubePieceCount(DateTime? date, DateTime? date_1)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!date.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("CubePieceCount");
            }
            if (date.Value > DateTime.Today)
            {
                TempData["Msg"] = "The selected date cannot be in the future!";
                TempData["Msg"] = "The selected date cannot be in the future!";
                return RedirectToAction("CubePieceCount");
            }

            var selectedDate = date ?? DateTime.Now;
            var DataPoints = service.RetrieveCubePieceCountSummary(selectedDate.ToString("yyyy-MM-dd"));

            GetCubePieceCountGraphAndReport(selectedDate, DataPoints);

            return View();
        }

        public ActionResult GetCubePieceCountGraphAndReport(DateTime? date,(List<CubePieceCountSummary> raw, 
            List<CubePieceCountSummary> total, 
            List<CubePieceCountSummary> average) summary)
        {
            var selectedDate = date ?? DateTime.Now;
            
            //report view
            ViewBag.ReportViewer = GeneratePieceCountReport(selectedDate.ToString(), summary.raw);


            //graph

            var dataset1Dict1 = summary.total
                .ToDictionary(d => d.GroupTimeStamp.ToString("HH:mm"), d => d.TotalPieceCount);

            var dataset1Dict2 = summary.average
                .ToDictionary(d => d.GroupTimeStamp.ToString("HH:mm"), d => d.AveragePieceCount);

            var activeDevices = summary.raw
                .ToDictionary(d => d.GroupTimeStamp.ToString("HH:mm"), d => d.ActiveDevice);


            var labels = summary.total
                .Select(d => d.GroupTimeStamp.ToString("HH:mm"))
                .OrderBy(x => x)
                .ToList();

            int totalMin = 0, totalMax = 0;
            double avgMin = 0, avgMax = 0;

            if (summary.total.Any())
            {
                totalMin = summary.total.Min(x => x.TotalPieceCount);
                totalMax = summary.total.Max(x => x.TotalPieceCount);
            }

            if (summary.average.Any())
            {
                avgMin = summary.average.Min(x => x.AveragePieceCount);
                avgMax = summary.average.Max(x => x.AveragePieceCount);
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
            ViewBag.ActiveDevices = JsonConvert.SerializeObject(activeDevices);

            return View();
        }

        private ReportViewer GeneratePieceCountReport(string date, List<CubePieceCountSummary> data)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            int grandTotal = 0;
            grandTotal = data.Sum(record => record.TotalPieceCount);
            double avgTotal = 0.0;
            avgTotal = data.Any() ? data.Average(record => record.AveragePieceCount) : 0.0;


            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\CubePieceCountReport.rdlc";
            //reportViewer.LocalReport.DataSources.Add(new ReportDataSource("CubeSummary", service.GetCubePieceCountSummary(date)));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("CubeSummary", data));
            ReportParameter repDateTime = new ReportParameter("repDateTime", Convert.ToDateTime(date).ToString("dddd, MMMM dd, yyyy"));
            ReportParameter repGrandTotal = new ReportParameter("grandTotal", grandTotal.ToString());
            ReportParameter repAvg = new ReportParameter("avgPerHour", avgTotal.ToString("F2"));
            reportViewer.LocalReport.SetParameters(repDateTime);
            reportViewer.LocalReport.SetParameters(repGrandTotal);
            reportViewer.LocalReport.SetParameters(repAvg);

            return reportViewer;
        }

       
        public ActionResult PlotCubeCountGraph(DateTime? date)
        {
            var selectedDate = date ?? DateTime.Now;


            var DataPoints = service.RetrieveCubePieceCountSummary(selectedDate.ToString("yyyy-MM-dd"));

            var dataset1Dict1 = DataPoints.Item1
                .ToDictionary(d => d.GroupTimeStamp.ToString("HH:mm"), d => d.TotalPieceCount);

            var dataset1Dict2 = DataPoints.Item2
                .ToDictionary(d => d.GroupTimeStamp.ToString("HH:mm"), d => d.AveragePieceCount);


            var labels = DataPoints.Item1
                .Select(d => d.GroupTimeStamp.ToString("HH:mm"))
                .OrderBy(x => x)
                .ToList();

            int totalMin = 0, totalMax = 0;
            double avgMin = 0, avgMax = 0;

            if (DataPoints.Item1.Any())
            {
                totalMin = DataPoints.Item1.Min(x => x.TotalPieceCount);
                totalMax = DataPoints.Item1.Max(x => x.TotalPieceCount);
            }

            if (DataPoints.Item2.Any())
            {
                avgMin = DataPoints.Item2.Min(x => x.AveragePieceCount);
                avgMax = DataPoints.Item2.Max(x => x.AveragePieceCount);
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
    }
}