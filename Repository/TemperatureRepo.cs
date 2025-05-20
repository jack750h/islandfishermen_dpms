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

        public List<Temperature> GetTemperatures(string startDate, string endDate)
        {
            List<Temperature> temps = new List<Temperature>();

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

            return temps;
        }

        
    }

}
