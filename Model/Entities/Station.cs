using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class StationType
    {
        public int StationTypeID { get; set; }

        public string StationTypeName { get; set; }
    }

    public class Station
    {
        [Display(Name = "Station ID")]
        public int StationID { get; set; }

        [Display(Name = "French Name")]
        public string FrenchName { get; set; }

        [Display(Name = "English Name")]
        public string EnglishName { get; set; }

        [Display(Name = "Enabled")]
        public bool Enabled { get; set; }

        [Display(Name = "Station Type")]
        public int StationType { get; set; }

        [Display(Name = "Station Type")]
        public string StationTypeName { get; set; }

        [Display(Name = "Optimal High")]
        public decimal OptimalHigh { get; set; }

        [Display(Name = "Optimal Low")]
        public decimal OptimalLow { get; set; }

        [Display(Name = "Warning High")]
        public decimal WarningHigh { get; set; }

        [Display(Name = "Warning Low")]
        public decimal WarningLow { get; set; }

        [Display(Name = "Camera Link")]
        public string CameraLink { get; set; }

        public decimal Temp { get; set; }

        public decimal BeltHertz { get; set; }

        public DateTime TempDateTime { get; set; }

        public string Unit { get; set; }

        public string Points { get; set; }

        [Display(Name = "Time BEFORE Alarm (in Seconds)")]
        public int TimeBeforeAlarm { get; set; }

        [Display(Name = "Time BETWEEN Alarms (in Seconds)")]
        public int TimeBetweenAlarm { get; set; }

        [Display(Name = "Lower Danger Group")]
        public int LowerRedGroup { get; set; }

        [Display(Name = "Lower Warning Group")]
        public int LowerYellowGroup { get; set; }

        [Display(Name = "Upper Warning Group")]
        public int UpperYellowGroup { get; set; }

        [Display(Name = "Upper Danger Group")]
        public int UpperRedGroup { get; set; }

        [Display(Name = "Lower Danger Group")]
        public string LowerRedGroupName { get; set; }

        [Display(Name = "Lower Warning Group")]
        public string LowerYellowGroupName { get; set; }

        [Display(Name = "Upper Warning Group")]
        public string UpperYellowGroupName { get; set; }

        [Display(Name = "Upper Danger Group")]
        public string UpperRedGroupName { get; set; }

        public string IPAddress { get; set; }

        public int Port { get; set; }

        public int ModBusAddress { get; set; }

        public int InputNumber { get; set; }

        public int DecimalDevision { get; set; }

        public DateTime LastGoodReading { get; set; }

        public bool SilenceAlert { get; set; }

        [Display(Name = "Automatically Re-enable Alerts.")]
        public bool AutoReEnableAlerts { get; set; }

        [Display(Name = "URL to Silence Alerts in SMS?")]
        public bool AllowSilence { get; set; }
    }
}
