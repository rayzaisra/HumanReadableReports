using HumanReadableReports.Core.Definition;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Examples.Examples
{
    public class Example8_PercentageColumns
    {
        public byte[] GeneratePerformanceReport(DataTable data)
        {
            var report = Report
                .From(data)
                .WithTitle("Sales Performance Report")
                .Column("Salesperson")
                .Column("TargetAmount").AsCurrency("IDR")
                .Column("ActualAmount").AsCurrency("IDR")
                .Column("Achievement").AsPercentage()  // Shows as percentage
                .Total("TargetAmount")
                .Total("ActualAmount");

            return report.ToExcel();
        }
    }
}
