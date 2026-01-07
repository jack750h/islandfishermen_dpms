using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class ScaleWeightRepo
    {
        private readonly DataAccess db;
        public List<ScaleWeightHourlyData> hourly_summaries;

        public ScaleWeightRepo()
        {
            db = new DataAccess();
            hourly_summaries = new List<ScaleWeightHourlyData>();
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
        
        public List<ScaleWeightByEmpl> GetScaleWeightDataByEmpl(string date)
        {

            List<ScaleWeightByEmpl> results = new List<ScaleWeightByEmpl>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetScaleWeightByEmplSummary", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedScaleWeightByEmpl(row));
            }

            return results;
        }

        public List<ScaleWeightByEmpl> GetScaleWeightDataByEmpl2(DateTime? startDate, DateTime? endDate)
        {

            List<ScaleWeightByEmpl> results = new List<ScaleWeightByEmpl>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDate", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetScaleWeightByEmplSummary2", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedScaleWeightByEmpl(row));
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

        private static ScaleWeightByEmpl SerializedScaleWeightByEmpl(DataRow row)
        {
            return new ScaleWeightByEmpl
            {
                Employee = row["Employee"] != DBNull.Value ? Convert.ToInt16(row["Employee"]) : 0,
                EmplName = row["EmplName"].ToString(),
                DeviceNo = row["DeviceNo"] != DBNull.Value ? Convert.ToInt16(row["DeviceNo"]) : 0,
                ProductID = row["ProductID"] != DBNull.Value ? Convert.ToInt16(row["ProductID"]) : 0,
                ProdName = row["ProdName"].ToString(),
                TotalWeight = row["TotalWeight"] != DBNull.Value ? Convert.ToDouble(row["TotalWeight"]) : 0.0,
                AvgPerHrs = row["AvgPerHrs"] != DBNull.Value ? Convert.ToDecimal(row["AvgPerHrs"]) : 0
            };
        }

        public ScaleWeightSummary GetScaleWeightSummary(string date)
        {
            
            var selectedDate = DateTime.Parse(date);
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Date", SqlDbType.Date) { Value = selectedDate }
            };

            var (hourlySummaries, grandTotal) = DbHelper.ExecuteTwoResultSets(
                "spGetScaleWeightSummary",
                parameters,
                reader => new ScaleWeightHourlyData
                {
                    HourStart = reader.GetDateTime(0),
                    TotalWeightPerHour = reader.IsDBNull(1) ? 0 : reader.GetDouble(1),
                    AverageWeightPerHour = reader.IsDBNull(2) ? 0 : reader.GetDouble(2),
                    Units = reader.IsDBNull(3) ? "" : reader.GetString(3)
                },
                reader => new ScaleWeightGrandTotalData
                {
                    GrandTotalNetWeight = reader.IsDBNull(0) ? 0 : reader.GetDouble(0),
                    GrandAverageNetWeight = reader.IsDBNull(1) ? 0 : reader.GetDouble(1)
                }
            );
            hourly_summaries = hourlySummaries;
            return new ScaleWeightSummary
            {
                SelectedDate = selectedDate,
                HourlySummaries = hourlySummaries,
                GrandTotal = grandTotal
            };
        }

        public ScaleWeightSummary GetScaleWeightSummary2(DateTime? startDate, DateTime? endDate)
        {

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@StartDate", SqlDbType.DateTime) { Value = startDate },
                new SqlParameter("@EndDate", SqlDbType.DateTime) { Value = endDate }
            };

            var (hourlySummaries, grandTotal) = DbHelper.ExecuteTwoResultSets(
                "spGetScaleWeightSummary2",
                parameters,
                reader => new ScaleWeightHourlyData
                {
                    HourStart = reader.GetDateTime(0),
                    TotalWeightPerHour = reader.IsDBNull(1) ? 0 : reader.GetDouble(1),
                    AverageWeightPerHour = reader.IsDBNull(2) ? 0 : reader.GetDouble(2),
                    Units = reader.IsDBNull(3) ? "" : reader.GetString(3)
                },
                reader => new ScaleWeightGrandTotalData
                {
                    GrandTotalNetWeight = reader.IsDBNull(0) ? 0 : reader.GetDouble(0),
                    GrandAverageNetWeight = reader.IsDBNull(1) ? 0 : reader.GetDouble(1)
                }
            );
            hourly_summaries = hourlySummaries;
            return new ScaleWeightSummary
            {
                SelectedDate = startDate,
                HourlySummaries = hourlySummaries,
                GrandTotal = grandTotal
            };
        }


        public List<ScaleWeightHourlyData> scaleWeightList()
        {
            return hourly_summaries;
        }

    }
}
