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
    public class LobsterPieceCountRepo
    {
        private readonly DataAccess db;

        public LobsterPieceCountRepo()
        {
            db = new DataAccess();
        }

        private static LobsterPieceCount SerializedLobsterCountData(DataRow row)
        {
            return new LobsterPieceCount
            {
                IntervalTime = row["interval_time"] != DBNull.Value ? Convert.ToDateTime(row["interval_time"]) : DateTime.MinValue,
                ButcheringSum = row["Butchering - Sum of CountRate"] != DBNull.Value ? Convert.ToInt32(row["Butchering - Sum of CountRate"]) : 0,
              
            };
        }

        private static LobsterStationPieceCount SerializedLobsterStationCountData(DataRow row)
        {
            return new LobsterStationPieceCount
            {
                Station = row["Station"] != DBNull.Value ? Convert.ToInt16(row["Station"]) : 0,
                TotalCount = row["BatchCount"] != DBNull.Value ? Convert.ToInt16(row["BatchCount"]) : 0,
                TransDateTime = row["TransDateTime"] != DBNull.Value ? Convert.ToDateTime(row["TransDateTime"]) : DateTime.MinValue,
                AvgPerHrs = Convert.ToDecimal(row["avgPerHrs"])
            };
        }

        public List<LobsterPieceCount> GetLobsterGraphCount(string date)
        {

            List<LobsterPieceCount> results = new List<LobsterPieceCount>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };


            DataTable dt = db.GetData("spGetGraphLobsterButchering", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedLobsterCountData(row));
            }


            return results;
        }
        
        public List<LobsterPieceCount> GetLobsterGraphCountCumulative(string date)
        {

            List<LobsterPieceCount> results = new List<LobsterPieceCount>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };


            DataTable dt = db.GetData("spGetGraphLobsterButchering2", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedLobsterCountData(row));
            }


            return results;
        }
        public List<LobsterStationPieceCount> GetLobsterStationCount(string date)
        {

            List<LobsterStationPieceCount> results = new List<LobsterStationPieceCount>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@TransDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };


            DataTable dt = db.GetData("spGetBatchCountByStation", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedLobsterStationCountData(row));
            }


            return results;
        }

        public List<LobsterStationPieceCount> GetLobsterStationCount2(DateTime? startDate, DateTime? endDate)
        {

            List<LobsterStationPieceCount> results = new List<LobsterStationPieceCount>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };


            DataTable dt = db.GetData("spGetBatchCountByStation2", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedLobsterStationCountData(row));
            }


            return results;
        }

    }
}
