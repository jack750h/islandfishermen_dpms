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
    public class TemperatureRepo
    {
        private readonly DataAccess db;

        public TemperatureRepo()
        {
            db = new DataAccess();
        }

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
                    Port = row["Port"] != DBNull.Value ? Convert.ToInt32(row["Port"]) : (int?)null,
                    Reading = row["Reading"] != DBNull.Value ? Convert.ToDouble(row["Reading"]) : (double?)null,
                    RecDateTime = row["RecDateTime"] != DBNull.Value ? Convert.ToDateTime(row["RecDateTime"]) : (DateTime?)null,
                    RawData = row["RawData"] != DBNull.Value ? Convert.ToString(row["RawData"]) : "",
                    HasReading = row["Reading"] != DBNull.Value
                };
            }
            catch (Exception ex)
            {
                ExceptionHandler.Handle(ex);
                return new GaugeTemperatures();
            }
        }

        //Return list of station latest temperature
        public List<GaugeTemperatures> GetStationTemperatures()
        {
            List<GaugeTemperatures> temps = new List<GaugeTemperatures>();
            try
            {
                DataTable dt = db.GetData("spGetStationLatestReadings");

                foreach (DataRow row in dt.Rows)
                {
                    var data = SerializedGaugeData(row);
                    if (data != null)
                        temps.Add(data);
                }
            }
            catch (Exception ex)
            {
                // Centralized logging
                ExceptionHandler.Handle(ex); 
            }

            return temps;
        }

        public List<Temperature> GetTemperatures(string startDate, string endDate)
        {
            List<Temperature> temps = new List<Temperature>();

            try
            {
                List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Date, 0, endDate, ParameterDirection.Input),
            };

                DataTable dt = db.GetData("spGetTopReadingsUDP", parms);

                foreach (DataRow row in dt.Rows)
                {
                    temps.Add(SerializedTemperatureData(row));
                }
            } catch (Exception ex)
            {
                // Centralized logging
                ExceptionHandler.Handle(ex);
                temps = new List<Temperature>();
            }

            return temps;
        }

        public List<Temperature> GetTemperatureByPort(string date, int port)
        {
            List<Temperature> temps = new List<Temperature>();

            try
            {

                List<ParmStruct> parms = new List<ParmStruct> 
                {
                    new ParmStruct("@RecDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
                    new ParmStruct("@Port", SqlDbType.Int, 0, port, ParameterDirection.Input),
                };

                DataTable dt = db.GetData("spGetAllReadingsByDateAndPort", parms);

                foreach (DataRow row in dt.Rows)
                {
                    temps.Add(SerializedTemperatureData(row));
                }

            } catch (Exception ex)
            {
                temps = new List<Temperature>();
            }

            return temps;
        }

    }

}
