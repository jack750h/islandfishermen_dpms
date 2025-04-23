
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace DAL
{
    public static class DbHelper
    {
        private static readonly string _connectionString = ConfigurationManager
            .ConnectionStrings["ConnStr"]
            .ConnectionString;

        public static (List<T1>, T2) ExecuteTwoResultSets<T1, T2>(
            string storedProcedureName,
            List<SqlParameter> parameters,
            Func<SqlDataReader, T1> mapFirstResult,
            Func<SqlDataReader, T2> mapSecondResult)
            where T1 : class
            where T2 : class, new()
        {
            var firstResults = new List<T1>();
            T2 secondResult = new T2();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(storedProcedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters.ToArray());

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = mapFirstResult(reader);
                        if (item != null)
                            firstResults.Add(item);
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        secondResult = mapSecondResult(reader);
                    }
                }
            }

            return (firstResults, secondResult);
        }
    }
}
