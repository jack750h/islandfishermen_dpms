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

            var startDateTime = DateTime.Today.Date; // Sets time to 00:00:00
            var endDateTime = DateTime.Today.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

            LobsterPieceCount(startDateTime, endDateTime);

            return View();
        }

        [HttpPost]
        public ActionResult LobsterPieceCount(DateTime? startDateTime, DateTime? endDateTime)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!startDateTime.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("LobsterPieceCount");
            }
            if (endDateTime.Value > DateTime.Today.Date.AddHours(23).AddMinutes(59).AddSeconds(59))
            {
                TempData["Msg"] = "The selected date cannot be in the future!";
                return RedirectToAction("LobsterPieceCount");
            }

            var start = (startDateTime ?? DateTime.Now).Date; // Sets time to 00:00:00
            var end = (endDateTime ?? DateTime.Now).Date.AddHours(23).AddMinutes(59).AddSeconds(59);

            var DataPoints = service.RetrieveLobsterPieceCount(start.ToString("yyyy-MM-dd"));

            var DataPointsCumulative = service.RetrieveLobsterPieceCountCumulative(start.ToString("yyyy-MM-dd"));

            var StationCount = service.GetLobsterStationCount2(startDateTime, endDateTime);

           // var StationCount = service.GetLobsterStationCount2(startDateTime, endDateTime);

            GetLobsterPieceCountGraphAndReport2(startDateTime, endDateTime, DataPoints, DataPointsCumulative, StationCount);

            return View();
        }
        //[HttpPost]
        //public ActionResult LobsterPieceCount(DateTime? date)
        //{
        //    if (Session["Username"] == null)
        //        return RedirectToAction("NoPermission", "Login");

        //    if (!date.HasValue)
        //    {
        //        TempData["Msg"] = "A date must be selected!";
        //        return RedirectToAction("LobsterPieceCount");
        //    }
        //    if (date.Value > DateTime.Today)
        //    {
        //        TempData["Msg"] = "The selected date cannot be in the future!";
        //        return RedirectToAction("LobsterPieceCount");
        //    }

        //    var selectedDate = date ?? DateTime.Now;
        //    var DataPoints = service.RetrieveLobsterPieceCount(selectedDate.ToString("yyyy-MM-dd"));
        //    var StationCount = service.GetLobsterStationCount(selectedDate.ToString("yyyy-MM-dd"));

        //    GetLobsterPieceCountGraphAndReport(selectedDate, DataPoints, StationCount);

        //    return View();
        //}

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
            //var cumulativeFiltered = stationCount.ToList();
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

        public ActionResult GetLobsterPieceCountGraphAndReport2(DateTime? startDate, DateTime? endDate, List<LobsterPieceCount> raw, List<LobsterPieceCount> raw2, List<LobsterStationPieceCount> stationCount)
        {
           // var selectedDate = date ?? DateTime.Now;

            //report view
            ViewBag.ReportViewer = GeneratePieceCountReport2(startDate, endDate, stationCount);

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

             var labelsCumulative = raw2
                .Select(d => d.IntervalTime.ToString("HH:mm"))
                .OrderBy(x => x)
                .ToList();

            //Cumulative Graph
            var cumulativeFiltered = stationCount.Where(x => x.TotalCount > 0).OrderBy(x => x.TransDateTime).ToList();
            //var cumulativeFiltered = stationCount.OrderBy(x => x.TransDateTime).ToList();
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


            //// Pass data as ViewBag to the view
            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict1);
            ViewBag.DateInitial = Convert.ToDateTime(startDate).ToString("dddd, MMMM dd, yyyy");

            ViewBag.CumulativeLabels = JsonConvert.SerializeObject(labelsCumulative);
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

        private ReportViewer GeneratePieceCountReport2(DateTime? startDate, DateTime? endDate, List<LobsterStationPieceCount> data)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\LobsterPieceCountReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("LobsterCount", data));
            ReportParameter repDateTime = new ReportParameter("repDateTime", Convert.ToDateTime(startDate).ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(repDateTime);

            return reportViewer;
        }
    }
}