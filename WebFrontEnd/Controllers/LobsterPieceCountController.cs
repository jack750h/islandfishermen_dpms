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
using System.Globalization;

namespace WebFrontEnd.Controllers
{
    public class LobsterPieceCountController : Controller
    {
        private readonly LobsterPieceCountService service = new LobsterPieceCountService();

        public ActionResult LobsterPieceCount()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();


            LobsterPieceCount(DateTime.Today);

            return View();
        }

        [HttpPost]
        public ActionResult LobsterPieceCount(DateTime? date)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!date.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("LobsterPieceCount");
            }
            if (date.Value > DateTime.Today)
            {
                TempData["Msg"] = "The selected date cannot be in the future!";
                return RedirectToAction("LobsterPieceCount");
            }

            var selectedDate = date ?? DateTime.Now;
            var DataPoints = service.RetrieveLobsterPieceCount(selectedDate.ToString("yyyy-MM-dd"));
            var StationCount = service.GetLobsterStationCount(selectedDate.ToString("yyyy-MM-dd"));

            GetLobsterPieceCountGraphAndReport(selectedDate, DataPoints, StationCount);

            return View();
        }

        public ActionResult GetLobsterPieceCountGraphAndReport(DateTime? date, List<LobsterPieceCount> raw, List<LobsterStationPieceCount> stationCount)
        {
            var selectedDate = date ?? DateTime.Now;

            //report view
            ViewBag.ReportViewer = GeneratePieceCountReport(selectedDate.ToString(), stationCount);

            int grandTotal = 0;
            grandTotal = raw.Sum(record => record.ButcheringSum);

            ViewBag.GrandTotal = grandTotal;

            //graph

            var dataset1Dict1 = raw
                .ToDictionary(d => d.IntervalTime.ToString("HH:mm"), d => d.ButcheringSum);


            var labels = raw
                .Select(d => d.IntervalTime.ToString("HH:mm"))
                .OrderBy(x => x)
                .ToList();

            //Cumulative Graph
            var cumulativeFiltered = stationCount.Where(x => x.TotalCount > 0).OrderBy(x => x.TransDateTime).ToList();
            int totalCount = cumulativeFiltered.Sum(x => x.TotalCount);

            //First and last timestamps
            DateTime startTime = stationCount.First().TransDateTime;
            DateTime endTime = stationCount.Last().TransDateTime;

            // Generate hourly labels (X-axis)
            List<string> xLabels = new List<string>();
            for (var dt = startTime; dt <= endTime; dt = dt.AddHours(1))
            {
                xLabels.Add(dt.ToString("HH:mm", CultureInfo.InvariantCulture));
            }

            // Cumulative Y data
            List<int> yLabels = new List<int>();
            int sum = 0;
            foreach (var item in cumulativeFiltered)
            {
                sum += item.TotalCount;
                yLabels.Add(sum);
            }


            // Pass data as ViewBag to the view
            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict1);
            ViewBag.DateInitial = selectedDate.ToString("yyyy-MM-dd");

            ViewBag.CumulativeLabels = JsonConvert.SerializeObject(labels);
            ViewBag.CumulativeData = JsonConvert.SerializeObject(yLabels);
            ViewBag.CumulativeTotalCount = JsonConvert.SerializeObject(totalCount);

            return View();
        }

        private ReportViewer GeneratePieceCountReport(string date, List<LobsterStationPieceCount> data)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\LobsterPieceCountReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("LobsterCount", data));
            ReportParameter repDateTime = new ReportParameter("repDateTime", Convert.ToDateTime(date).ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(repDateTime);

            return reportViewer;
        }
    }
}