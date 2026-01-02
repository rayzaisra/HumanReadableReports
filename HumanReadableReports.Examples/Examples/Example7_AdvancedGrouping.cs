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
    public class Example7_AdvancedGrouping
    {
        public void YearlyGrouping(DataTable data)
        {
            var report = Report
                .From(data)
                .WithTitle("Yearly Summary")
                .Column("Date").AsDate("yyyy")
                .Column("Department")
                .Column("Budget").AsCurrency("IDR")
                .Column("Actual").AsCurrency("IDR")
                .GroupBy("Date", GroupingType.Year)  // Group by year
                .Total("Budget")
                .Total("Actual");

            byte[] excel = report.ToExcel();
            System.IO.File.WriteAllBytes("yearly_summary.xlsx", excel);
        }

        public void CategoryGrouping(DataTable data)
        {
            var report = Report
                .From(data)
                .WithTitle("Sales by Category")
                .Column("Category")
                .Column("Product")
                .Column("UnitsSold").AsNumber()
                .Column("Revenue").AsCurrency("IDR")
                .GroupBy("Category", GroupingType.Value)  // Group by category value
                .Total("UnitsSold")
                .Total("Revenue");

            byte[] excel = report.ToExcel();
            System.IO.File.WriteAllBytes("category_report.xlsx", excel);
        }
    }

}
