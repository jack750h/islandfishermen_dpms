using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
	public class ScaleWeightController: Controller
	{
        private readonly ScaleWeightService service = new ScaleWeightService();

        public ActionResult ScaleWeight()
        {
            //if (Session["Username"] == null || (bool)Session["DPMSPieceCountRead"] == false)
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            ViewBag.ReportViewer = GenerateScaleWeightReport(DateTime.Today.ToString("yyyy-MM-dd"));
            PlotScaleWeightGraph(DateTime.Today);

            return View();
        }

        [HttpPost]
        public ActionResult ScaleWeight(DateTime? date, DateTime? date_1)
        {
            //if (Session["Username"] == null || (bool)Session["DPMSPieceCountRead"] == false)
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!date.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("ScaleWeight");
            }
            //if (date.Value > DateTime.Today)
            //{
            //    TempData["Msg"] = "The selected date cannot be in the future!";
            //    TempData["Msg"] = "The selected date cannot be in the future!";
            //    return RedirectToAction("ScaleWeight");
            //}

            ViewBag.ReportViewer = GenerateScaleWeightReport(date.Value.ToString("yyyy-MM-dd"));
            PlotScaleWeightGraph(date);

            return View();
        }

        private ReportViewer GenerateScaleWeightReport(string date)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ScaleWeightReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("ScaleWeight", service.GetScaleWeightBonus(date)));
            ReportParameter repDateTime = new ReportParameter("repDateTime", Convert.ToDateTime(date).ToString("dddd, MMMM dd, yyyy"));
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

            // Pass data as ViewBag to the view
            ViewBag.Labels = JsonConvert.SerializeObject(labels);
            ViewBag.Dataset1 = JsonConvert.SerializeObject(dataset1Dict);
            ViewBag.DateInitial = selectedDate.ToString("yyyy-MM-dd");
        
            return View();
        }
    }

}
