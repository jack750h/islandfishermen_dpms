using Microsoft.Reporting.WebForms;
using Model;
using Newtonsoft.Json;
using ReportViewerForMvc;
using Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace WebFrontEnd.Controllers
{
	public class BaaderController: Controller
    {
        private readonly BaaderService service = new BaaderService();

        public ActionResult Baader()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            //var startDateTime = DateTime.Today.Date; // Sets time to 00:00:00
            //var endDateTime = DateTime.Today.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            //ViewBag.StartDate = startDateTime;
            //ViewBag.EndDate = endDateTime;
            //var BaaderData = service.RetrieveBaaderData(true, startDateTime, endDateTime);

            ////report view
            //ViewBag.ReportViewer = GenerateBaaderReport(startDateTime.ToString(), endDateTime.ToString(), BaaderData);

            return View();
        }

        [HttpPost]
        public ActionResult BaaderHistory(bool boolOnlyLast, DateTime? startDateTime, DateTime? endDateTime)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!startDateTime.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("CubePieceCount");
            }
            if (endDateTime.Value > DateTime.Today.Date.AddHours(23).AddMinutes(59).AddSeconds(59))
            {
                TempData["Msg"] = "The selected date cannot be in the future!";

                return RedirectToAction("CubePieceCount");
            }
            
            var BaaderData = service.RetrieveBaaderData(boolOnlyLast, startDateTime, endDateTime);
            ViewBag.StartDate = startDateTime;
            ViewBag.EndDate = endDateTime;
            //report view
            ViewBag.ReportViewer = GenerateBaaderReport(startDateTime.ToString(), endDateTime.ToString(), BaaderData);

            return View();
        }

        private ReportViewer GenerateBaaderReport(string startDateTime, string endDateTime, List<Baader> info)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };


            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\BaaderReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("BaaderInfo", info));
            ReportParameter[] parameters = new ReportParameter[]
            {
                new ReportParameter("startDate", startDateTime),
                new ReportParameter("endDate", endDateTime)
            };

            reportViewer.LocalReport.SetParameters(parameters);

            return reportViewer;
        }
        

        public ActionResult BaaderHistory()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            var startDateTime = DateTime.Today.Date; // Sets time to 00:00:00
            var endDateTime = DateTime.Today.Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            ViewBag.StartDate = startDateTime;
            ViewBag.EndDate = endDateTime;
            var BaaderData = service.RetrieveBaaderData(true, startDateTime, endDateTime);

            //report view
            ViewBag.ReportViewer = GenerateBaaderReport(startDateTime.ToString(), endDateTime.ToString(), BaaderData);

            return View();
        }

    }
}