using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// Represents a single temperature reading from a sensor.
    /// </summary>
    public class Temperature
    {
        // IP address of the temperature sensor/device
        public string IP { get; set; }

        // Port number of the temperature sensor
        public int Port { get; set; }

        // The recorded temperature value
        public decimal Reading { get; set; }

        // The date and time when the reading was recorded
        public DateTime RecDateTime { get; set; }

        // Raw unprocessed data string received from the device
        public string RawData { get; set; }
    }

    /// <summary>
    /// Represents the latest temperature reading and configuration for a station used in a gauge display.
    /// </summary>
    public class GaugeTemperatures
    {
        // Unique identifier for the station
        public int StationID { get; set; }

        // Station name in English
        public string EnglishName { get; set; }

        // Station name in French
        public string FrenchName { get; set; }

        // Indicates if the station is active and should be displayed
        public bool Enabled { get; set; }

        // Type/category of the station (e.g., room sensor, equipment, etc.)
        public int StationType { get; set; }

        // Upper bound of the optimal temperature range
        public double OptimalHigh { get; set; }

        // Lower bound of the optimal temperature range
        public double OptimalLow { get; set; }

        // Threshold for high warning (above this is considered dangerous)
        public double WarningHigh { get; set; }

        // Threshold for low warning (below this is considered dangerous)
        public double WarningLow { get; set; }

        // Port associated with the station (nullable in case it's not yet assigned)
        public int? Port { get; set; }

        // Latest temperature reading (nullable if no data is available)
        public double? Reading { get; set; }

        // Date and time of the latest reading (nullable if no data is available)
        public DateTime? RecDateTime { get; set; }

        // Raw data received from the device, potentially for debugging or parsing
        public string RawData { get; set; }

        // Indicates if a valid reading is available
        public bool HasReading { get; set; }
    }
}
