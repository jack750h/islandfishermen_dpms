using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DAL
{
    public static class ExceptionHandler
    {
        public static void Handle(Exception ex, [CallerMemberName] string methodName = "")
        {
            // Print the error to console with function name
            Console.WriteLine($"[{DateTime.Now}] Exception in method: {methodName}");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");

            // Log to debug (for development environments)
            Debug.WriteLine($"Exception in {methodName}: {ex}");

            // TODO: Save to a database, file, or other logging service
            SaveExceptionToDatabase(ex, methodName);
        }

        private static void SaveExceptionToDatabase(Exception ex, string methodName)
        {
            // This is where you'd call a stored procedure or write to a log table.
            // Example:
            /*
            using (SqlConnection conn = new SqlConnection("YourConnectionString"))
            {
                SqlCommand cmd = new SqlCommand("spLogException", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MethodName", methodName);
                cmd.Parameters.AddWithValue("@Message", ex.Message);
                cmd.Parameters.AddWithValue("@StackTrace", ex.StackTrace);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            */

            // For now, we just simulate it
            Console.WriteLine("Simulating saving exception to database...");
        }
    }
}
