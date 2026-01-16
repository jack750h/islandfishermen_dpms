using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class BaaderRepo
    {
        private readonly DataAccess db;

        public BaaderRepo()
        {
            db = new DataAccess();
        }

        private static Baader SerializedBaaderData(DataRow row)
        {
            return new Baader
            {
                ID = row["ID"] != DBNull.Value ? Convert.ToInt32(row["ID"]) : 0,
                MachineName = row["MachineName"] != DBNull.Value ? row["MachineName"].ToString() : string.Empty,
                MachineSpeed = row["MachineSpeed"] != DBNull.Value ? row["MachineSpeed"].ToString() : string.Empty, // Note: was "MachineName"
                SetSpeed = row["SetSpeed"] != DBNull.Value ? row["SetSpeed"].ToString() : string.Empty,
                AutomaticSpeedOff = row["AutomaticSpeedOff"] != DBNull.Value ? row["AutomaticSpeedOff"].ToString() : string.Empty,
                LastMinute = row["LastMinute"] != DBNull.Value ? row["LastMinute"].ToString() : string.Empty,
                FiveMinAvg = row["FiveMinAvg"] != DBNull.Value ? row["FiveMinAvg"].ToString() : string.Empty,
                Processed = row["Processed"] != DBNull.Value ? row["Processed"].ToString() : string.Empty,
                ShortFeed = row["ShortFeed"] != DBNull.Value ? row["ShortFeed"].ToString() : string.Empty,
                ProcessingTime = row["ProcessingTime"] != DBNull.Value ? row["ProcessingTime"].ToString() : string.Empty,
                Average = row["Average"] != DBNull.Value ? row["Average"].ToString() : string.Empty,
                LastCrab = row["LastCrab"] != DBNull.Value ? row["LastCrab"].ToString() : string.Empty,
                RecDateTime = row["RecDateTime"] != DBNull.Value ? Convert.ToDateTime(row["RecDateTime"]) : DateTime.MinValue,
                InsDateTime = row["InsDateTime"] != DBNull.Value ? Convert.ToDateTime(row["InsDateTime"]) : DateTime.MinValue
            };
        }


        public List<Baader> RetrieveBaaderData(bool boolOnlyLast, DateTime? startDateTime, DateTime? endDateTime)
        {

            List<Baader> info = new List<Baader>(); ;

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@BoolOnlyLast", SqlDbType.Bit, 0, boolOnlyLast, ParameterDirection.Input),
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDateTime, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDateTime, ParameterDirection.Input)
            };


            DataTable dt = db.GetData("spGetBaaderData", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(SerializedBaaderData(row));
            }

            return info;
        }

    }
}
