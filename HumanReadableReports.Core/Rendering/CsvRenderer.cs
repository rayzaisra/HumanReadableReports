using HumanReadableReports.Core.Core;
using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Rendering
{
    public class CsvRenderer : IReportRenderer
    {
        public byte[] Render(ProcessedReport report)
        {
            var csv = new StringBuilder();

            // Title
            csv.AppendLine(EscapeCsv(report.Title));
            csv.AppendLine();

            // Headers
            for (int i = 0; i < report.Columns.Count; i++)
            {
                if (i > 0) csv.Append(",");
                csv.Append(EscapeCsv(report.Columns[i].DisplayName));
            }
            csv.AppendLine();

            // Data
            foreach (var group in report.Groups)
            {
                // Group header
                if (report.Groups.Count > 1)
                {
                    csv.AppendLine(EscapeCsv(group.GroupName));
                }

                // Rows
                foreach (var row in group.Rows)
                {
                    for (int i = 0; i < report.Columns.Count; i++)
                    {
                        if (i > 0) csv.Append(",");

                        var col = report.Columns[i];
                        var value = row[col.Name];
                        var formatted = col.FormatValue(value);
                        csv.Append(EscapeCsv(formatted.ToString()));
                    }
                    csv.AppendLine();
                }

                // Subtotals
                if (group.Subtotals.Count > 0)
                {
                    csv.Append("Subtotal:");
                    for (int i = 1; i < report.Columns.Count; i++)
                    {
                        csv.Append(",");
                        var col = report.Columns[i];
                        if (group.Subtotals.ContainsKey(col.Name))
                        {
                            var value = group.Subtotals[col.Name];
                            var formatted = col.FormatValue(value);
                            csv.Append(EscapeCsv(formatted.ToString()));
                        }
                    }
                    csv.AppendLine();
                }
            }

            // Grand totals
            if (report.GrandTotals.Count > 0)
            {
                csv.AppendLine();
                csv.Append("Grand Total:");
                for (int i = 1; i < report.Columns.Count; i++)
                {
                    csv.Append(",");
                    var col = report.Columns[i];
                    if (report.GrandTotals.ContainsKey(col.Name))
                    {
                        var value = report.GrandTotals[col.Name];
                        var formatted = col.FormatValue(value);
                        csv.Append(EscapeCsv(formatted.ToString()));
                    }
                }
                csv.AppendLine();
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }

        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }

        public string GetContentType()
        {
            return "text/csv";
        }

        public string GetFileExtension()
        {
            return ".csv";
        }
    }
}
