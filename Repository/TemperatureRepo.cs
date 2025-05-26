using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    /// <summary>
    /// Repository class responsible for accessing temperature data from the database.
    /// </summary>
    public class TemperatureRepo
    {
        private readonly DataAccess db;

        public TemperatureRepo()
        {
            // Initialize the DataAccess object which handles low-level DB operations.
            db = new DataAccess();
        }

        /// <summary>
        /// Maps a DataRow to a Temperature model.
        /// </summary>
        private static Temperature SerializedTemperatureData(DataRow row)
        {
            return new Temperature
            {
                IP = row["IP"] != DBNull.Value ? Convert.ToString(row["IP"]) : "",
                Port = row["Port"] != DBNull.Value ? Convert.ToInt16(row["Port"]) : 0,
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                Reading = row["Reading"] != DBNull.Value ? Convert.ToDecimal(row["Reading"]) : 0,
                RawData = row["RawData"] != DBNull.Value ? Convert.ToString(row["RawData"]) : ""
            };
        }

        /// <summary>
        /// Maps a DataRow to a GaugeTemperatures model with proper null checks and conversions.
        /// </summary>
        private static GaugeTemperatures SerializedGaugeData(DataRow row)
        {
            try
            {
                return new GaugeTemperatures
                {
                    StationID = row["StationID"] != DBNull.Value ? Convert.ToInt32(row["StationID"]) : 0,
                    EnglishName = row["EnglishName"] != DBNull.Value ? Convert.ToString(row["EnglishName"]) : "",
                    FrenchName = row["FrenchName"] != DBNull.Value ? Convert.ToString(row["FrenchName"]) : "",
                    Enabled = row["Enabled"] != DBNull.Value && Convert.ToBoolean(row["Enabled"]),
                    StationType = row["StationType"] != DBNull.Value ? Convert.ToInt32(row["StationType"]) : 0,
                    OptimalHigh = row["OptimalHigh"] != DBNull.Value ? Convert.ToDouble(row["OptimalHigh"]) : 0.0,
                    OptimalLow = row["OptimalLow"] != DBNull.Value ? Convert.ToDouble(row["OptimalLow"]) : 0.0,
                    WarningHigh = row["WarningHigh"] != DBNull.Value ? Convert.ToDouble(row["WarningHigh"]) : 0.0,
                    WarningLow = row["WarningLow"] != DBNull.Value ? Convert.ToDouble(row["WarningLow"]) : 0.0,
                    Port = row["Port"] != DBNull.Value ? Convert.ToInt32(row["Port"]) : 0,
                    Reading = row["Reading"] != DBNull.Value ? Convert.ToDouble(row["Reading"]) : 0.0,
                    RecDateTime = row["RecDateTime"] != DBNull.Value ? Convert.ToDateTime(row["RecDateTime"]) : DateTime.Now,
                    RawData = row["RawData"] != DBNull.Value ? Convert.ToString(row["RawData"]) : "",
                    HasReading = row["Reading"] != DBNull.Value
                };
            }
            catch (Exception ex)
            {
                // Log the exception and return a default object
                ExceptionHandler.Handle(ex);
                return new GaugeTemperatures();
            }
        }

        /// <summary>
        /// Retrieves the most recent temperature readings for all stations.
        /// </summary>
        public List<GaugeTemperatures> GetStationTemperatures()
        {
            List<GaugeTemperatures> temps = new List<GaugeTemperatures>();

            try
            {
                // Execute stored procedure to get data
                DataTable dt = db.GetData("spGetStationLatestReadings");

                // Map each row to GaugeTemperatures object
                foreach (DataRow row in dt.Rows)
                {
                    var data = SerializedGaugeData(row);
                    if (data != null)
                        temps.Add(data);
                }
            }
            catch (Exception ex)
            {
                // Log any exception
                ExceptionHandler.Handle(ex);
            }

            return temps;
        }

        /// <summary>
        /// Retrieves temperature readings between a date range using a stored procedure.
        /// </summary>
        public List<Temperature> GetTemperatures(string startDate, string endDate)
        {
            List<Temperature> temps = new List<Temperature>();

            try
            {
                // Prepare parameters
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                    new ParmStruct("@EndDate", SqlDbType.Date, 0, endDate, ParameterDirection.Input),
                };

                // Execute stored procedure to get data
                DataTable dt = db.GetData("spGetTopReadingsUDP", parms);

                // Map each row to Temperature object
                foreach (DataRow row in dt.Rows)
                {
                    temps.Add(SerializedTemperatureData(row));
                }
            }
            catch (Exception ex)
            {
                // Log exception and return empty list
                ExceptionHandler.Handle(ex);
                temps = new List<Temperature>();
            }

            return temps;
        }

        /// <summary>
        /// Retrieves all temperature readings for a specific port on a specific date.
        /// </summary>
        public List<Temperature> GetTemperatureByPort(string date, int port)
        {
            List<Temperature> temps = new List<Temperature>();

            try
            {
                // Prepare parameters
                List<ParmStruct> parms = new List<ParmStruct>
                {
                    new ParmStruct("@RecDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
                    new ParmStruct("@Port", SqlDbType.Int, 0, port, ParameterDirection.Input),
                };

                // Execute stored procedure to get data
                DataTable dt = db.GetData("spGetAllReadingsByDateAndPort", parms);

                // Map each row to Temperature object
                foreach (DataRow row in dt.Rows)
                {
                    temps.Add(SerializedTemperatureData(row));
                }
            }
            catch (Exception ex)
            {
                // Log exception and return empty list
                ExceptionHandler.Handle(ex);
                temps = new List<Temperature>();
            }

            return temps;
        }
    }
}
