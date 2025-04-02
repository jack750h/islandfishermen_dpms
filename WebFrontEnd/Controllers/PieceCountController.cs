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
    public class PieceCountController : Controller
    {
        private readonly PieceCountService service = new PieceCountService();

        public ActionResult PieceCount()
        {
            //if (Session["Username"] == null || (bool)Session["DPMSPieceCountRead"] == false)
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            //ViewBag.ReportViewer = GeneratePieceCountReport(DateTime.Today.ToString("yyyy-MM-dd"));
            //PlotGraph(DateTime.Today, DateTime.Today);
            PlotCubeCountGraph(DateTime.Today);

            return View();
        }

        [HttpPost]
        public ActionResult PieceCount(DateTime? date, DateTime? date_1)
        {
            //if (Session["Username"] == null || (bool)Session["DPMSPieceCountRead"] == false)
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!date.HasValue || !date_1.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("PieceCount");
            }
            if ((date.Value > DateTime.Today) || (date_1.Value > DateTime.Today))
            {
                TempData["Msg"] = "The selected date cannot be in the future!";
                TempData["Msg"] = "The selected date cannot be in the future!";
                return RedirectToAction("PieceCount");
            }

            //ViewBag.ReportViewer = GeneratePieceCountReport(date.Value.ToString("yyyy-MM-dd"));
            //PlotGraph(date, date_1);
            PlotCubeCountGraph(date);

            return View();
        }

        private ReportViewer GeneratePieceCountReport(string date)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\PieceCountReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("EmplTotals", service.GetPieceCountEmplTotals(date)));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProdTotals", service.GetPieceCountProdTotals(date)));
            ReportParameter genDateTime = new ReportParameter("genDateTime", DateTime.Now.ToString("dddd, MMMM dd, yyyy"));
            ReportParameter repDateTime = new ReportParameter("repDateTime", Convert.ToDateTime(date).ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(genDateTime);
            reportViewer.LocalReport.SetParameters(repDateTime);

            return reportViewer;
        }

        public ActionResult PlotGraph(DateTime? date, DateTime? date2)
        {
            var selectedDate = date ?? DateTime.Now;
            var comparedDate = date2 ?? DateTime.Now;

            var DataPoints = service.RetrievePieceCount(selectedDate.ToString("yyyy-MM-dd"), comparedDate.ToString("yyyy-MM-dd"));

            var dataset1Dict = DataPoints.GraphData_1
                .ToDictionary(d => d.QuarterHourSeries.ToString("HH:mm"), d => d.Today);
            var dataset2Dict = DataPoints.GraphData_2
                .ToDictionary(d => d.QuarterHourSeries.ToString("HH:mm"), d => d.Today);

            var labels = DataPoints.GraphData_1
                .Select(d => d.QuarterHourSeries.ToString("HH:mm"))
                .Union(DataPoints.GraphData_2.Select(d => d.QuarterHourSeries.ToString("HH:mm")))
                .OrderBy(x => x)
                .ToList();

            // Pass data as ViewBag to the view
            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict);
            ViewBag.Dataset2 = JsonConvert.SerializeObject(dataset2Dict);
            ViewBag.DateInitial = DataPoints.DateInitial;
            ViewBag.DateCompare = DataPoints.DateCompare;

            return View();
        }

        public ActionResult PlotCubeCountGraph(DateTime? date)
        {
            var selectedDate = date ?? DateTime.Now;


            var DataPoints = service.RetrieveCubePieceCount(selectedDate.ToString("yyyy-MM-dd"));

            var dataset1Dict = DataPoints.GraphData_1
                .ToDictionary(d => d.GroupTimeStamp.ToString("HH:mm"), d => d.TotalPieceCount);
           

            var labels = DataPoints.GraphData_1
                .Select(d => d.GroupTimeStamp.ToString("HH:mm"))
                .OrderBy(x => x)
                .ToList();

            // Pass data as ViewBag to the view
            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict);
            //ViewBag.Dataset2 = JsonConvert.SerializeObject(dataset2Dict);
            ViewBag.DateInitial = DataPoints.DateInitial;
            //ViewBag.DateCompare = DataPoints.DateCompare;

            return View();
        }
    }
}