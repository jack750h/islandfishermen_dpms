using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace WebFrontEnd.Controllers
{
    public class DeviceController : Controller
    {
        private readonly StationService service = new StationService();

        public ActionResult DevMonitoring()
        {
            return View(service.GetDeviceInfo());
        }
    }
}