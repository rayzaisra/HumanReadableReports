using HumanReadableReports.Core.Definition;
using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Examples.Examples
{
    public class Example2_GroupedReport
    {
        public byte[] GenerateMonthlyReport(DataTable data)
        {
            var report = Report
                .From(data)
                .WithTitle("Monthly Sales Analysis 2024")
                .Column("TransactionDate", "Date").AsDate("dd MMM yyyy")
                .Column("CustomerName", "Customer")
                .Column("ProductName", "Product")
                .Column("Quantity").AsNumber()
                .Column("TotalAmount", "Amount").AsCurrency("IDR")
                .GroupBy("TransactionDate", GroupingType.Month)  // Groups by month
                .Total("Quantity")
                .Total("TotalAmount");

            return report.ToExcel();
        }
    }
}
