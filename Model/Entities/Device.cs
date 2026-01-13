using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Device
    {

        [Display(Name = "IP Address")]
        public string IPAddress { get; set; }

        [Display(Name = "Device ID")]
        public int DeviceID { get; set; }

        [Display(Name = "Device Name")]
        public string DeviceName { get; set; }

        [Display(Name = "Device Type")]
        public string DeviceType { get; set; }

        [Display(Name = "Function #")]
        public string FunctionNo { get; set; }

        [Display(Name = "Function Name")]
        public string FunctionName { get; set; }

        [Display(Name = "Date_LastNoData")]
        public DateTime Date_LastNoData { get; set; }

        [Display(Name = "Date_LastData")]
        public DateTime Date_LastData { get; set; }

        [Display(Name = "Device Type #")]
        public int DeviceTypeINT { get; set; }
        
        [Display(Name = "Online")]
        public string Online { get; set; }
    }
}