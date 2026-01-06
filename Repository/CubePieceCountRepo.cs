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
    public class CubePieceCountRepo
    {
        private readonly DataAccess db;

        public CubePieceCountRepo()
        {
            db = new DataAccess();
        }

        private static CubeGraphData SerializedCubeGraphData(DataRow row)
        {
            return new CubeGraphData
            {
                GroupTimeStamp = Convert.ToDateTime(row["GroupedTimeStamp"]),
                Sorter_01L_Added = row["Sorter_01L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_01L_Added"]) : 0,
                Sorter_02L_Added = row["Sorter_02L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_02L_Added"]) : 0,
                Sorter_03L_Added = row["Sorter_03L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_03L_Added"]) : 0,
                Sorter_04L_Added = row["Sorter_04L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_04L_Added"]) : 0,
                Sorter_05L_Added = row["Sorter_05L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_05L_Added"]) : 0,
                Sorter_06L_Added = row["Sorter_06L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_06L_Added"]) : 0,
                Sorter_07L_Added = row["Sorter_07L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_07L_Added"]) : 0,
                Sorter_08L_Added = row["Sorter_08L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_08L_Added"]) : 0,
                Sorter_09L_Added = row["Sorter_09L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_09L_Added"]) : 0,
                Sorter_10L_Added = row["Sorter_10L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_10L_Added"]) : 0,
                Sorter_11L_Added = row["Sorter_11L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_11L_Added"]) : 0,
                Sorter_12L_Added = row["Sorter_12L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_12L_Added"]) : 0,
                Sorter_13L_Added = row["Sorter_13L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_13L_Added"]) : 0,
                Sorter_14L_Added = row["Sorter_14L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_14L_Added"]) : 0,
                Sorter_15L_Added = row["Sorter_15L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_15L_Added"]) : 0,
                Sorter_16L_Added = row["Sorter_16L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_16L_Added"]) : 0,
                Sorter_17L_Added = row["Sorter_17L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_17L_Added"]) : 0,
                Sorter_18L_Added = row["Sorter_18L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_18L_Added"]) : 0,
                Sorter_19L_Added = row["Sorter_19L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_19L_Added"]) : 0,
                Sorter_20L_Added = row["Sorter_20L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_20L_Added"]) : 0,
                Sorter_21L_Added = row["Sorter_21L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_21L_Added"]) : 0,
                Sorter_22L_Added = row["Sorter_22L_Added"] != DBNull.Value ? Convert.ToInt16(row["Sorter_22L_Added"]) : 0,
                TotalPieceCount = row["Total_Piece_Count"] != DBNull.Value ? Convert.ToInt16(row["Total_Piece_Count"]) : 0
            };
        }

        private static CubePieceCountSummary SerializedCubePieceCountSummary(DataRow row)
        {
            return new CubePieceCountSummary
            {
                GroupTimeStamp = Convert.ToDateTime(row["GroupedTimeStamp"]),
                TotalPieceCount = row["TotalPieces"] != DBNull.Value ? Convert.ToInt32(row["TotalPieces"]) : 0,
                ActiveDevice = row["ActiveDevice"] != DBNull.Value ? Convert.ToInt32(row["ActiveDevice"]) : 0,
                AveragePieceCount = row["AveragePerSorter"] != DBNull.Value ? Convert.ToDouble(row["AveragePerSorter"]) : 0.0
            };
        }

        public CubePieceCount GetCubePieceCount(string date)
        {

            List<CubeGraphData> results = new List<CubeGraphData>();
            
            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@selectedDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };

            
            DataTable dt = db.GetData("spGetCubePieceCount", parms);
            
            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedCubeGraphData(row));
            }

            
            return new CubePieceCount
            {
                DateInitial = date,
                GraphData_1 = results,
            };
        }


        public List<CubeGraphData> GetCubeListPieceCount(string date)
        {

            List<CubeGraphData> results = new List<CubeGraphData>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@selectedDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };


            DataTable dt = db.GetData("spGetCubePieceCount", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedCubeGraphData(row));
            }

            return results; 
        }


        public List<CubePieceCountSummary> GetCubePieceCountSummary(string date)
        {

            List<CubePieceCountSummary> results = new List<CubePieceCountSummary>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@selectedDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };


            DataTable dt = db.GetData("spGenerateCubePieceCount", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedCubePieceCountSummary(row));
            }

            return results;
        }

        public List<CubeStations> GetCubeCountPerStation(string date)
        {
            List<CubeStations> info = new List<CubeStations>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@selectedDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetCubeCountsPerStations", parms);

            foreach (DataRow row in dt.Rows)
            {
                CubeStations cubeData = new CubeStations
                {
                    Station1 = row["Station1"].ToString(),
                    Station2 = row["Station2"].ToString(),
                    Station3 = row["Station3"].ToString(),
                    Station4 = row["Station4"].ToString(),
                    Station5 = row["Station5"].ToString(),
                    Station6 = row["Station6"].ToString(),
                    Station7 = row["Station7"].ToString(),
                    Station8 = row["Station8"].ToString(),
                    Station9 = row["Station9"].ToString(),
                    Station10 = row["Station10"].ToString(),
                    Station11 = row["Station11"].ToString(),
                    Station12 = row["Station12"].ToString(),
                    Station13 = row["Station13"].ToString(),
                    Station14 = row["Station14"].ToString(),
                    Station15 = row["Station15"].ToString(),
                    Station16 = row["Station16"].ToString(),
                    Station17 = row["Station17"].ToString(),
                    Station18 = row["Station18"].ToString(),
                    Station19 = row["Station19"].ToString(),
                    Station20 = row["Station20"].ToString(),
                    Station21 = row["Station21"].ToString(),
                    Station22 = row["Station22"].ToString(),
                };

                info.Add(cubeData);
            }
            return info;
        }

        public List<CubeStations2> GetCubeCountPerStation2(DateTime? startDate, DateTime? endDate)
        {
            List<CubeStations2> info = new List<CubeStations2>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@StartDateTime", SqlDbType.DateTime, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDateTime", SqlDbType.DateTime, 0, endDate, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetCubeCountsPerStations2", parms);

            foreach (DataRow row in dt.Rows)
            {
                CubeStations2 cubeData = new CubeStations2
                {
                    Station = row["Station"].ToString(),
                    Counts = Convert.ToDecimal(row["Counts"]),
                    AvgPerHrs = Convert.ToDecimal(row["avgPerHrs"])
                };

                info.Add(cubeData);
            }
            return info;
        }
    }
}
