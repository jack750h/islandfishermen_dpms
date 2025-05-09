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
    public class CheckWeightRepo
    {
        private readonly DataAccess db;
        
        public CheckWeightRepo()
        {
            db = new DataAccess();
        }

        private static CheckWeight SerializedCheckweightData(DataRow row)
        {
            return new CheckWeight
            {
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                Hour = row["Hour"] != DBNull.Value ? Convert.ToInt16(row["Hour"]) : 0,
                DeviceId = row["Device_ID"] != DBNull.Value ? Convert.ToInt16(row["Device_ID"]) : 0,
                ProductId = row["Product_ID"] != DBNull.Value ? Convert.ToInt16(row["Product_ID"]) : 0,
                Name = row["Name"].ToString(),
                TotalNet = row["TotalNet"] != DBNull.Value ? Convert.ToDouble(row["TotalNet"]) : 0.0,

            };
        }

        public List<CheckWeight> GetCheckWeightGraphData(string date)
        {

            List<CheckWeight> results = new List<CheckWeight>();

            List<ParmStruct> parms = new List<ParmStruct>
            {
                new ParmStruct("@SelectedDate", SqlDbType.Date, 0, date, ParameterDirection.Input),
            };

            DataTable dt = db.GetData("spGetCheckWeightScaleBonus", parms);

            foreach (DataRow row in dt.Rows)
            {
                results.Add(SerializedCheckweightData(row));
            }

            return results;
        }

        

    }
}
