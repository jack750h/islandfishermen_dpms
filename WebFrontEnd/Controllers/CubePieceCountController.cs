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
            //if (Session["Username"] == null || (bool)Session["DPMSPieceCountRead"] == false)
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            ViewBag.ReportViewer = GeneratePieceCountReport(DateTime.Today.ToString("yyyy-MM-dd"));
            PlotCubeCountGraph(DateTime.Today);

            return View();
        }

        [HttpPost]
        public ActionResult CubePieceCount(DateTime? date, DateTime? date_1)
        {
            //if (Session["Username"] == null || (bool)Session["DPMSPieceCountRead"] == false)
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

            ViewBag.ReportViewer = GeneratePieceCountReport(date.Value.ToString("yyyy-MM-dd"));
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

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\CubePieceCountReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("PieceCountTotals", service.GetPieceCountStationTotals(date)));
            //reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ProdTotals", service.GetPieceCountProdTotals(date)));
            ReportParameter repDateTime = new ReportParameter("repDateTime", Convert.ToDateTime(date).ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(repDateTime);

            return reportViewer;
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