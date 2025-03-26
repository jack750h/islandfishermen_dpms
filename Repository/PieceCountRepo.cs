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
    public class PieceCountRepo
    {
        private readonly DataAccess db;

        public PieceCountRepo()
        {
            db = new DataAccess();
        }

        public List<PieceCountEmplTotals> GetPieceCountEmplTotals(string date)
        {
            List<PieceCountEmplTotals> info = new List<PieceCountEmplTotals>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Workdate", SqlDbType.Date, 0, date, ParameterDirection.Input),
                new ParmStruct("@BonusType", SqlDbType.Int, 0, 3, ParameterDirection.Input),
                new ParmStruct("@LocationId", SqlDbType.Int, 0, 0, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("sp_CalcBonusOnDate", parms);

            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt32(row["EmplNo"]) != 0)
                    info.Add(PopulatePieceCountEmplTotalsObj(row));
            }

            return info;
        }

        public List<PieceCountProdTotals> GetPieceCountProdTotals(string date)
        {
            List<PieceCountProdTotals> info = new List<PieceCountProdTotals>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Workdate", SqlDbType.Date, 0, date, ParameterDirection.Input),
                new ParmStruct("@BonusType", SqlDbType.Int, 0, 3, ParameterDirection.Input),
                new ParmStruct("@LocationId", SqlDbType.Int, 0, 0, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("sp_CalcBonusProductSummaryOnDate", parms);

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulatePieceCountProdTotalsObj(row));
            }

            return info;
        }

        private static PieceCountEmplTotals PopulatePieceCountEmplTotalsObj(DataRow row)
        {
            PieceCountEmplTotals info = new PieceCountEmplTotals()
            {
                EmplNo = Convert.ToInt32(row["EmplNo"]),
                EmplName = row["EmplName"].ToString(),
                Product = Convert.ToInt32(row["Product"]),
                Prodname = row["Prodname"].ToString(),
                Hrs_Worked = Convert.ToDecimal(row["Hrs_Worked"]),
                Empl_units = Convert.ToDecimal(row["Empl_units"]),
                Station = row["Station"].ToString()
            };

            return info;
        }

        private static PieceCountProdTotals PopulatePieceCountProdTotalsObj(DataRow row)
        {
            return new PieceCountProdTotals
            {
                Product = Convert.ToInt32(row["Product"]),
                Prodname = row["Prodname"].ToString(),
                Sum_units = Convert.ToDecimal(row["Sum_units"]),
                Hrs_Worked = Convert.ToDecimal(row["Hrs_Worked"]),
                AvgEmplRate = Convert.ToDecimal(row["AvgEmplRate"])
            };
        }

        private static GraphData SerializedGraphData(DataRow row)
        {
            return new GraphData
            {
                QuarterHourSeries = Convert.ToDateTime(row["QuarterHourStart"]),
                Today = Convert.ToInt16(row["Today"]),
            };
        }

        public PiceCountGraphData GetGraphData(string date1, string date2)
        {

            List<GraphData> results = new List<GraphData>();
            List<GraphData> results2 = new List<GraphData>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Date, 0, date1, ParameterDirection.Input),
            };

            List<ParmStruct> parms2 = new List<ParmStruct>
            {
                new ParmStruct("@Date", SqlDbType.Date, 0, date2, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetGraphData", parms);
            DataTable dt2 = db.GetData("spGetGraphData", parms2);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedGraphData(row));
            }

            foreach (DataRow row in dt2.Rows)
            {
                results2.Add(SerializedGraphData(row));
            }

            return new PiceCountGraphData
            {
                DateInitial = date1,
                DateCompare = date2,
                GraphData_1 = results,
                GraphData_2 = results2
            };
        }

    }
}
