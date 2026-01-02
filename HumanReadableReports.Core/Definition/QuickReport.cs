using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Definition
{
    public static class QuickReport
    {
        /// <summary>
        /// Create a report with all columns auto-detected
        /// </summary>
        public static Report Auto(DataTable data, string title = "Report")
        {
            return Report
                .From(data)
                .WithTitle(title)
                .AutoDetectColumns();
        }

        /// <summary>
        /// Create a report with all columns auto-detected
        /// </summary>
        public static Report Auto(List<Dictionary<string, object>> data, string title = "Report")
        {
            return Report
                .From(data)
                .WithTitle(title)
                .AutoDetectColumns();
        }

        /// <summary>
        /// Create a simple table report (all columns as text)
        /// </summary>
        public static Report Simple(DataTable data, string title = "Report")
        {
            var report = Report.From(data).WithTitle(title);

            foreach (DataColumn col in data.Columns)
            {
                report.Column(col.ColumnName);
            }

            return report;
        }
    }
}
