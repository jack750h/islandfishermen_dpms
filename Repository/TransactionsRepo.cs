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
    public class TransactionsRepo
    {
        private readonly DataAccess db;

        public TransactionsRepo()
        {
            db = new DataAccess();
        }

        private static Transactions SerializedTransactionsData(DataRow row)
        {

            return new Transactions
            {
                Product_ID = row["Product_ID"] != DBNull.Value ? Convert.ToInt16(row["Product_ID"]) : 0,
                TransNo = row["TransNo"] != DBNull.Value ? Convert.ToInt64(row["TransNo"]) : 0,
                Device_ID = row["Device_ID"] != DBNull.Value ? Convert.ToInt16(row["Device_ID"]) : 0,
                Gross = row["Gross"] != DBNull.Value ? Convert.ToDouble(row["Gross"]) : 0.0,
                Tare = row["Tare"] != DBNull.Value ? Convert.ToDouble(row["Tare"]) : 0.0,
                Net = row["Net"] != DBNull.Value ? Convert.ToDouble(row["Net"]) : 0.0,
                Units = row["Units"] != DBNull.Value ? Convert.ToString(row["Units"]) : "",
                Device_IP = row["Device_IP"] != DBNull.Value ? Convert.ToString(row["Device_IP"]) : "",
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                InsDateTime = Convert.ToDateTime(row["InsDateTime"]),
                Enabled = row["Enabled"] != DBNull.Value ? Convert.ToBoolean(row["Enabled"]) : false
            };
        }

        private static TransactionWithProduct SerializedTransaction(DataRow row)
        {

            return new TransactionWithProduct
            {
                Product_ID = row["Product_ID"] != DBNull.Value ? Convert.ToInt16(row["Product_ID"]) : 0,
                TransNo = row["TransNo"] != DBNull.Value ? Convert.ToInt64(row["TransNo"]) : 0,
                Device_ID = row["Device_ID"] != DBNull.Value ? Convert.ToInt16(row["Device_ID"]) : 0,
                Gross = row["Gross"] != DBNull.Value ? Convert.ToDouble(row["Gross"]) : 0.0,
                Tare = row["Tare"] != DBNull.Value ? Convert.ToDouble(row["Tare"]) : 0.0,
                Net = row["Net"] != DBNull.Value ? Convert.ToDouble(row["Net"]) : 0.0,
                Units = row["Units"] != DBNull.Value ? Convert.ToString(row["Units"]) : "",
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                Description = row["Description"] != DBNull.Value ? Convert.ToString(row["Description"]) : "",
                Enabled = row["Enabled"] != DBNull.Value ? Convert.ToBoolean(row["Enabled"]) : false,
                Grade_ID = row["Grade_ID"] != DBNull.Value ? Convert.ToInt32(row["Grade_ID"]) : 0,
                Supplier_ID = row["Supplier_ID"] != DBNull.Value ? Convert.ToInt32(row["Supplier_ID"]) : 0,
                RecOrBox = row["RecOrBox"] != DBNull.Value ? Convert.ToInt32(row["RecOrBox"]) : 0
            };
        }

        private static ProductionReportList SerializedProductionReport(DataRow row)
        {//start
            return new ProductionReportList
            {
                Product_ID = row["Product_ID"] != DBNull.Value ? Convert.ToInt16(row["Product_ID"]) : 0,
                TransNo = row["TransNo"] != DBNull.Value ? Convert.ToInt64(row["TransNo"]) : 0,
                Device_ID = row["Device_ID"] != DBNull.Value ? Convert.ToInt16(row["Device_ID"]) : 0,
                DeviceName = "", //row["DeviceName"] != DBNull.Value ? Convert.ToString(row["DeviceName"]) : "",
                Gross = row["Gross"] != DBNull.Value ? Convert.ToDouble(row["Gross"]) : 0.0,
                Tare = row["Tare"] != DBNull.Value ? Convert.ToDouble(row["Tare"]) : 0.0,
                Net = row["Net"] != DBNull.Value ? Convert.ToDouble(row["Net"]) : 0.0,
                Units = row["Units"] != DBNull.Value ? Convert.ToString(row["Units"]) : "",
                Device_IP = row["Device_IP"] != DBNull.Value ? Convert.ToString(row["Device_IP"]) : "",
                RecDateTime = Convert.ToDateTime(row["RecDateTime"]),
                InsDateTime = Convert.ToDateTime(row["InsDateTime"]),
                ProductName = row["ProductName"] != DBNull.Value ? Convert.ToString(row["ProductName"]) : "",
                Enabled = row["Enabled"] != DBNull.Value ? Convert.ToBoolean(row["Enabled"]) : false,
                Grade_ID = row["Grade_ID"] != DBNull.Value ? Convert.ToInt16(row["Grade_ID"]) : 0,
                Supplier_ID = row["Supplier_ID"] != DBNull.Value ? Convert.ToInt16(row["Supplier_ID"]) : 0,
                RecOrBox = row["RecOrBox"] != DBNull.Value ? Convert.ToInt16(row["RecOrBox"]) : 0,
            };
        }


        public (List<ProductionReportList> transactions, decimal totalNet) GetTransactionReport(string startDate, string endDate)
        {
            List<ProductionReportList> transactions = new List<ProductionReportList>();
            decimal totalNet = 0;

            List<ParmStruct> parameters = new List<ParmStruct> {
                new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                new ParmStruct("@EndDate", SqlDbType.Date, 50, endDate, ParameterDirection.Input),
             };

            DataTable dt = db.GetData("spGetFilteredProductionReport", parameters);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (i == dt.Rows.Count - 1)
                {
                    totalNet = dt.Rows[i].Field<decimal>("TotalNet");
                }
                else
                {
                    transactions.Add(SerializedProductionReport(dt.Rows[i]));
                }
            }

            return (transactions, totalNet);
        }

        public List<ProductionReportList> GetReportTransactions(string startDate, string endDate)
        {
            var transactions = new List<ProductionReportList>();


            var parameters = GetCommonParameters(startDate, endDate);

            DataTable dt = db.GetData("spGetFilteredProductionReport", parameters);

            foreach (DataRow row in dt.Rows)
            {
                transactions.Add(SerializedProductionReport(row));
            }


            return transactions;
        }

        private List<ParmStruct> GetCommonParameters(string startDate, string endDate)
        {
            return new List<ParmStruct> {
            new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
            new ParmStruct("@EndDate", SqlDbType.Date, 50, endDate, ParameterDirection.Input),
            };
        }
        private List<ParmStruct> GetCommonParameters2(string startDate, string endDate)
        {
            return new List<ParmStruct> {
            new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
            new ParmStruct("@EndDate", SqlDbType.Date, 50, endDate, ParameterDirection.Input),
            
            };
        }

        public List<ProductionReportList> GetReportTransactions2(string startDate, string endDate)
        {
            var transactions = new List<ProductionReportList>();


            var parameters = GetCommonParameters2(startDate, endDate);

            DataTable dt = db.GetData("spGetFilteredProductionReport", parameters);

            foreach (DataRow row in dt.Rows)
            {
                transactions.Add(SerializedProductionReport(row));
            }


            return transactions;
        }
        public decimal GetTotalNet(string startDate, string endDate)
        {
            try
            {
                List<ParmStruct> parameters = new List<ParmStruct> {
                    new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                    new ParmStruct("@EndDate", SqlDbType.Date, 50, endDate, ParameterDirection.Input),
                 };

                DataTable dt = db.GetData("spGetFilteredProductionReport", parameters);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0;
                }

                if (dt.Columns.Contains("TotalNet"))
                {
                    return dt.Rows[0].Field<decimal>("TotalNet");
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetTotalNet: {ex.Message}");
                return 0;
            }
        }

        public decimal GetTotalNet2(string startDate, string endDate)
        {
            try
            {
                List<ParmStruct> parameters = new List<ParmStruct> {
                    new ParmStruct("@StartDate", SqlDbType.Date, 0, startDate, ParameterDirection.Input),
                    new ParmStruct("@EndDate", SqlDbType.Date, 50, endDate, ParameterDirection.Input),

                 };

                DataTable dt = db.GetData("spGetNetTotalReport2", parameters);

                if (dt == null || dt.Rows.Count == 0)
                {
                    return 0;
                }

                if (dt.Columns.Contains("TotalNet"))
                {
                    return dt.Rows[0].Field<decimal>("TotalNet");
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetTotalNet: {ex.Message}");
                return 0;
            }
        }

        public List<TransactionWithProduct> GetTransactionList()
        {
            List<TransactionWithProduct> transactions = new List<TransactionWithProduct>();
            DataTable dt = db.GetData("spGetTransactionsList");

            foreach (DataRow row in dt.Rows)
            {
                transactions.Add(SerializedTransaction(row));
            }

            return transactions;
        }

        public bool UpdateTransaction(string transNo, int productId, decimal tare, decimal gross)
        {
            try
            {
                decimal net = (gross - tare);

                List<ParmStruct> parameters = new List<ParmStruct> {
                new ParmStruct("@TransNo", SqlDbType.VarChar, 255, transNo, ParameterDirection.Input),
                new ParmStruct("@Tare", SqlDbType.Float, 50, tare, ParameterDirection.Input),
                new ParmStruct("@Gross", SqlDbType.Float, 50, gross, ParameterDirection.Input),
                new ParmStruct("@ProductId", SqlDbType.Int, 0, productId, ParameterDirection.Input),
                new ParmStruct("@Net", SqlDbType.Float, 50, net, ParameterDirection.Input),
            };

                int rowsAffected = db.SendData("spUpdateTransaction", parameters, CommandType.StoredProcedure);

                if (rowsAffected > 0)
                {
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DisableTransaction(string transNo)
        {
            try
            {
                List<ParmStruct> parameters = new List<ParmStruct>
                {
                    new ParmStruct("@TransNo", SqlDbType.VarChar, 255, transNo, ParameterDirection.Input),
                };

                int rowsAffected = db.SendData("spDisableTransaction", parameters, CommandType.StoredProcedure);

                if (rowsAffected > 0)
                {
                    return true;
                }

                return false;

            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool AddTransaction(int device, int product, decimal tare, decimal gross, string units)
        {
            try
            {
                List<ParmStruct> parameters = new List<ParmStruct> {
                new ParmStruct("@Device_ID", SqlDbType.Int, 50, device, ParameterDirection.Input),
                new ParmStruct("@Product_ID", SqlDbType.Int, 50, product, ParameterDirection.Input),
                new ParmStruct("@Tare", SqlDbType.Float, 50, tare, ParameterDirection.Input),
                new ParmStruct("@Gross", SqlDbType.Float, 50, tare, ParameterDirection.Input),
            };

                int rowsAffected = db.SendData("spAddProduct", parameters, CommandType.StoredProcedure);

                if (rowsAffected > 0)
                {
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}
