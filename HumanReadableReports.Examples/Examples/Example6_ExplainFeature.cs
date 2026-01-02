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
    public class Example6_ExplainFeature
    {
        public void GenerateWithExplanation(DataTable data)
        {
            var report = Report
                .From(data)
                .WithTitle("Monthly Revenue Report")
                .Column("Month").AsDate("MMM yyyy")
                .Column("Revenue").AsCurrency("IDR")
                .GroupBy("Month", GroupingType.Month)
                .Total("Revenue");

            // Get human-readable explanation
            string explanation = report.ExplainLikeImFive();

            // Output:
            // 📊 Report Summary
            // This report shows 156 records organized into 12 groups.
            // 💰 Total Revenue: Rp 1.250.000.000,00
            // 🏆 Highest group: December 2024 with Rp 150.000.000,00
            // 📈 Trend: Growing by 15.3% from start to end.
            // ✅ All calculations have been verified and formatted for easy reading.

            Console.WriteLine(explanation);

            // Generate the actual report
            byte[] excelFile = report.ToExcel();
            System.IO.File.WriteAllBytes("revenue_report.xlsx", excelFile);
        }
    }

}
