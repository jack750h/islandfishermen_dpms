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
                ButcheringSum = row["Butchering - Sum of CountRate"] != DBNull.Value ? Convert.ToInt16(row["Butchering - Sum of CountRate"]) : 0,
              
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

    }
}
