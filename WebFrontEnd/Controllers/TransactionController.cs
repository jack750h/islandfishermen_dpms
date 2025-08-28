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


namespace WebFrontEnd.Controllers
{
    public class TransactionController : Controller
    {
        private readonly TransactionService service = new TransactionService();

        public ActionResult Transaction(DateTime? date = null, DateTime? date_1 = null)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            if (date == null)
                date = DateTime.Today;

            if (date_1 == null)
                date_1 = DateTime.Today;

            ViewBag.StartDate = date?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");
            ViewBag.EndDate = date_1?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");

            //Transaction Total

            //decimal totalNet = service.GetTotalNet(DateTime.Today.ToString("yyyy-MM-dd"), DateTime.Today.ToString("yyyy-MM-dd"));
            //ViewBag.GrandTotal = totalNet;

            //ViewBag.ReportViewer = GenerateProductionReport(DateTime.Today.ToString("yyyy-MM-dd"), DateTime.Today.ToString("yyyy-MM-dd"));

            decimal totalNet = service.GetTotalNet(date?.ToString("yyyy-MM-dd"), date_1?.ToString("yyyy-MM-dd"));
            ViewBag.GrandTotal = totalNet;

            ViewBag.ReportViewer = GenerateProductionReport(date?.ToString("yyyy-MM-dd"), date_1?.ToString("yyyy-MM-dd"));

            return View();
        }

        [HttpPost]
        public ActionResult ProductionReport(DateTime? date, DateTime? date_1)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!date.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("ProductionReport");
            }

            //Transaction Total
            decimal totalNet = service.GetTotalNet(date.Value.ToString("yyyy-MM-dd"), date_1.Value.ToString("yyyy-MM-dd"));
            ViewBag.GrandTotal = totalNet;
            ViewBag.ReportViewer = GenerateProductionReport(date.Value.ToString("yyyy-MM-dd"), date_1.Value.ToString("yyyy-MM-dd"));
     

            return View();
        }

        private ReportViewer GenerateProductionReport(string startDate, string endDate)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            decimal totalNet = service.GetTotalNet(startDate, endDate);

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionReport.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Transactions", service.GetReportTransactions(startDate, endDate)));
            ReportParameter repStartDateTime = new ReportParameter("repStartDate", Convert.ToDateTime(startDate).ToString("dddd, MMMM dd, yyyy"));
            ReportParameter repEndDateTime = new ReportParameter("repEndDate", Convert.ToDateTime(endDate).ToString("dddd, MMMM dd, yyyy"));
            reportViewer.LocalReport.SetParameters(repStartDateTime);
            reportViewer.LocalReport.SetParameters(repEndDateTime);
            
            return reportViewer;
        }

        [HttpPost]
        public Task<JsonResult> UpdateTransaction(string transNo, int descriptionId, decimal tare, decimal gross)
        {
            var success = service.UpdateTransaction(transNo, descriptionId, tare, gross);

            if (success)
            {
                return Task.FromResult(Json(new { success = true }));
            }
            else
            {
                return Task.FromResult(Json(new { success = false, message = "No rows were updated or an error occurred." }));
            }
        }

        [HttpPost]
        public Task<JsonResult> DeleteTransaction(string transNo)
        {
            var success = service.DisableTransaction(transNo);
            var message = success ? "Transaction removed successfully." : "Failed to remove transcation.";
            return Task.FromResult(Json(new { success, message }));
        }

        public ActionResult ReportSupplier()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (TempData["Msg"] != null)
                if (TempData["Msg"].ToString() != string.Empty)
                    ViewBag.Msg = TempData["Msg"].ToString();

            ViewBag.ReportViewer = GenerateReportSupplier(DateTime.Today.ToString("yyyy-MM-dd"), DateTime.Today.ToString("yyyy-MM-dd"));
            ViewBag.SortFields = new List<string> { "Date", "Device", "Product", "Supplier" };


            return View();
        }

        [HttpPost]
        public ActionResult ReportSupplier(DateTime? date, DateTime? date_1)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (!date.HasValue)
            {
                TempData["Msg"] = "A date must be selected!";
                return RedirectToAction("ProductionReport");
            }

    
            ViewBag.ReportViewer = GenerateReportSupplier(date.Value.ToString("yyyy-MM-dd"), date_1.Value.ToString("yyyy-MM-dd"));
            ViewBag.SortFields = new List<string> { "Date", "Device", "Product", "Supplier" };


            return View();
        }

        private ReportViewer GenerateReportSupplier(string startDate, string endDate)
        {
            ReportViewer reportViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Local,
                AsyncRendering = false,
                SizeToReportContent = true
            };

            decimal totalNet = service.GetTotalNet2(startDate, endDate);

            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\Reports\ProductionReport2.rdlc";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("Transactions2", service.GetReportTransactions2(startDate, endDate)));
            ReportParameter repStartDateTime = new ReportParameter("repStartDate", Convert.ToDateTime(startDate).ToString("dddd, MMMM dd, yyyy"));
            ReportParameter repEndDateTime = new ReportParameter("repEndDate", Convert.ToDateTime(endDate).ToString("dddd, MMMM dd, yyyy"));
            ReportParameter repGrandTotal = new ReportParameter("repGrandTotal", totalNet.ToString());
            reportViewer.LocalReport.SetParameters(repStartDateTime);
            reportViewer.LocalReport.SetParameters(repEndDateTime);
            reportViewer.LocalReport.SetParameters(repGrandTotal);

            return reportViewer;
        }
        

    }

}