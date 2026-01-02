using HumanReadableReports.Core.Definition;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Examples.Examples
{
    public class Example5_MultipleFormats
    {
        public void GenerateAllFormats(DataTable data)
        {
            var report = Report
                .From(data)
                .WithTitle("Quarterly Financial Report")
                .Column("Quarter")
                .Column("Revenue").AsCurrency("IDR")
                .Column("Expenses").AsCurrency("IDR")
                .Column("Profit").AsCurrency("IDR")
                .Total("Revenue")
                .Total("Expenses")
                .Total("Profit");

            // Excel
            byte[] excelFile = report.ToExcel();
            System.IO.File.WriteAllBytes("report.xlsx", excelFile);

            // HTML
            byte[] htmlFile = report.ToHtml();
            System.IO.File.WriteAllBytes("report.html", htmlFile);

            // CSV
            byte[] csvFile = report.ToCsv();
            System.IO.File.WriteAllBytes("report.csv", csvFile);
        }
    }
}
