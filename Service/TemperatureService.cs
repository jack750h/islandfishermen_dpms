// Import necessary namespaces
using Model; // For Temperature and GaugeTemperatures model classes
using Repository; // For accessing TemperatureRepo
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Types; // Presumably for additional custom types

namespace Service
{
    // Service layer class responsible for business logic related to temperature data
    public class TemperatureService
    {
        // Private readonly instance of the repository used for data access
        private readonly TemperatureRepo repo;

        // Constructor initializes the repository
        public TemperatureService()
        {
            repo = new TemperatureRepo();
        }

        /// <summary>
        /// Gets temperature readings between the specified start and end dates.
        /// </summary>
        /// <param name="startDate">Start date in string format (yyyy-MM-dd)</param>
        /// <param name="endDate">End date in string format (yyyy-MM-dd)</param>
        /// <returns>List of Temperature records</returns>
        public List<Temperature> GetTemperatures(string startDate, string endDate)
        {
            return repo.GetTemperatures(startDate, endDate);
        }

        /// <summary>
        /// Gets the latest temperature readings for all stations to populate gauges.
        /// </summary>
        /// <returns>List of GaugeTemperatures (one per station)</returns>
        public List<GaugeTemperatures> GetStationTemperatures()
        {
            return repo.GetStationTemperatures();
        }

        /// <summary>
        /// Gets historical temperature readings for a specific port on a specific date.
        /// </summary>
        /// <param name="date">Date to fetch readings for (yyyy-MM-dd)</param>
        /// <param name="port">Port number of the temperature sensor</param>
        /// <returns>List of Temperature records for the port and date</returns>
        public List<Temperature> GetTemperatureByPort(string date, int port)
        {
            return repo.GetTemperatureByPort(date, port);
        }
    }
}
