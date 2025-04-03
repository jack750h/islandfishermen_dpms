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
    public class ScaleWeightRepo
    {
        private readonly DataAccess db;

        public ScaleWeightRepo()
        {
            db = new DataAccess();
        }

        private static ScaleWeightGraphData SerializedScaleWeightGraphData(DataRow row)
        {
            return new ScaleWeightGraphData
            {
                IntervalStart = Convert.ToDateTime(row["IntervalStart"]),
                AvgNetWeight = row["AvgNetWeight"] != DBNull.Value ? Convert.ToDouble(row["AvgNetWeight"]) : 0.0,
                
            };
        }

        public List<ScaleWeightGraphData> GetScaleWeightListGraph(string date)
        {

            List<ScaleWeightGraphData> results = new List<ScaleWeightGraphData>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetGraphScaleWeightBonus", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedScaleWeightGraphData(row));
            }

            return results;
        }

        public List<ScaleWeightBonus> GetScaleWeightBonusList(string date)
        {
            List<ScaleWeightBonus> results = new List<ScaleWeightBonus>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetScaleWeightBonus", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedScaleWeightBonusData(row));
            }

            return results;
        }

        private static ScaleWeightBonus SerializedScaleWeightBonusData(DataRow row)
        {
            return new ScaleWeightBonus
            {
                TransNo = row["TransNo"] != DBNull.Value ? Convert.ToInt64(row["TransNo"]) : 0,
                Employee = row["Employee"] != DBNull.Value ? Convert.ToInt16(row["Employee"]) : 0,
                TransactionCount = row["TransactionCount"] != DBNull.Value ? Convert.ToInt16(row["TransactionCount"]) : 0,
                FirstTransactionTime = Convert.ToDateTime(row["FirstTransactionTime"]),
                TotalNetWeight = row["TotalNetWeight"] != DBNull.Value ? Convert.ToDouble(row["TotalNetWeight"]) : 0.0,
                TotalGrossWeight = row["TotalGrossWeight"] != DBNull.Value ? Convert.ToDouble(row["TotalGrossWeight"]) : 0.0,
                AverageNetWeight = row["AverageNetWeight"] != DBNull.Value ? Convert.ToDouble(row["AverageNetWeight"]) : 0.0,
                AverageGrossWeight = row["AverageGrossWeight"] != DBNull.Value ? Convert.ToDouble(row["AverageGrossWeight"]) : 0.0

            };
        }

    }
}
