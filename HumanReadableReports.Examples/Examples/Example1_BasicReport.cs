using HumanReadableReports.Core.Definition;

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Examples.Examples
{
    public class Example1_BasicReport
    {
        public byte[] GenerateBasicReport()
        {
            // Get data from database
            DataTable data = GetDataFromStoredProcedure();

            // Create report with fluent API
            var report = Report
                .From(data)
                .WithTitle("Sales Report")
                .Column("Date").AsDate("dd MMM yyyy")
                .Column("Product")
                .Column("Amount").AsCurrency("IDR")
                .Total("Amount");

            // Generate Excel file
            return report.ToExcel();
        }

        private DataTable GetDataFromStoredProcedure()
        {
            using (var conn = new SqlConnection("your_connection_string"))
            {
                using (var cmd = new SqlCommand("sp_GetSalesData", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    var adapter = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }

}
