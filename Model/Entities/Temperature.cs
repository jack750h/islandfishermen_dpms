using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Temperature
    {
        public string IP { get; set; }
        public int Port { get; set; }
        public decimal Reading { get; set; }
        public DateTime RecDateTime { get; set; }
        public string RawData { get; set; }

    }

    public class GaugeTemperatures
    {
        public int StationID { get; set; }
        public string EnglishName { get; set; }
        public string FrenchName { get; set; }
        public bool Enabled { get; set; }
        public int StationType { get; set; }
        public double OptimalHigh { get; set; }
        public double OptimalLow { get; set; }
        public double WarningHigh { get; set; }
        public double WarningLow { get; set; }
        public int? Port { get; set; }
        public double? Reading { get; set; }
        public DateTime? RecDateTime { get; set; }
        public string RawData { get; set; }

        public Boolean HasReading { get; set; }
    }

}
