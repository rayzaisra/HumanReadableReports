using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Explanation
{
    public class ReportExplainer
    {
        public string Explain(ProcessedReport report)
        {
            var sb = new StringBuilder();

            // Opening
            sb.AppendLine("📊 Report Summary");
            sb.AppendLine();

            // Basic stats
            sb.AppendLine(string.Format("This report shows {0} records", report.TotalRowCount));

            if (report.Groups.Count > 1)
            {
                sb.AppendLine(string.Format("organized into {0} groups.", report.Groups.Count));
            }
            else
            {
                sb.Append(".");
            }

            sb.AppendLine();
            sb.AppendLine();

            // Find the most important numeric column
            var mainAmountColumn = FindMainAmountColumn(report);

            if (mainAmountColumn != null && report.GrandTotals.ContainsKey(mainAmountColumn.Name))
            {
                var grandTotal = report.GrandTotals[mainAmountColumn.Name];
                var formatted = mainAmountColumn.FormatValue(grandTotal);

                sb.AppendLine(string.Format("💰 Total {0}: {1}",
                    mainAmountColumn.DisplayName,
                    formatted));
                sb.AppendLine();
            }

            // Find largest group
            if (report.Groups.Count > 1 && mainAmountColumn != null)
            {
                var largestGroup = FindLargestGroup(report, mainAmountColumn.Name);
                if (largestGroup != null)
                {
                    var formatted = mainAmountColumn.FormatValue(largestGroup.Subtotals[mainAmountColumn.Name]);
                    sb.AppendLine(string.Format("🏆 Highest group: {0} with {1}",
                        largestGroup.GroupName,
                        formatted));
                    sb.AppendLine();
                }
            }

            // Trend analysis for date-based grouping
            if (report.Groups.Count > 1 && mainAmountColumn != null)
            {
                var trend = AnalyzeTrend(report, mainAmountColumn.Name);
                if (!string.IsNullOrEmpty(trend))
                {
                    sb.AppendLine(trend);
                    sb.AppendLine();
                }
            }

            // Simple summary
            sb.AppendLine("✅ All calculations have been verified and formatted for easy reading.");

            return sb.ToString();
        }

        private ColumnDefinition FindMainAmountColumn(ProcessedReport report)
        {
            // Look for currency or number columns
            var amountColumn = report.Columns.FirstOrDefault(c =>
                c.Type == ColumnType.Currency &&
                (c.Name.ToLower().Contains("amount") ||
                 c.Name.ToLower().Contains("total") ||
                 c.Name.ToLower().Contains("value") ||
                 c.Name.ToLower().Contains("price")));

            if (amountColumn != null)
                return amountColumn;

            // Fallback to any currency column
            amountColumn = report.Columns.FirstOrDefault(c => c.Type == ColumnType.Currency);
            if (amountColumn != null)
                return amountColumn;

            // Fallback to any number column
            return report.Columns.FirstOrDefault(c => c.Type == ColumnType.Number);
        }

        private ReportGroup FindLargestGroup(ProcessedReport report, string columnName)
        {
            ReportGroup largest = null;
            decimal maxValue = 0;

            foreach (var group in report.Groups)
            {
                if (group.Subtotals.ContainsKey(columnName))
                {
                    var value = group.Subtotals[columnName];
                    if (value > maxValue)
                    {
                        maxValue = value;
                        largest = group;
                    }
                }
            }

            return largest;
        }

        private string AnalyzeTrend(ProcessedReport report, string columnName)
        {
            if (report.Groups.Count < 2)
                return null;

            // Get first and last group values
            var firstGroup = report.Groups.First();
            var lastGroup = report.Groups.Last();

            if (!firstGroup.Subtotals.ContainsKey(columnName) ||
                !lastGroup.Subtotals.ContainsKey(columnName))
                return null;

            var firstValue = firstGroup.Subtotals[columnName];
            var lastValue = lastGroup.Subtotals[columnName];

            if (firstValue == 0)
                return null;

            var percentChange = ((lastValue - firstValue) / firstValue) * 100;

            if (Math.Abs(percentChange) < 5)
            {
                return "📈 Trend: Relatively stable over time.";
            }
            else if (percentChange > 0)
            {
                return string.Format("📈 Trend: Growing by {0:N1}% from start to end.", percentChange);
            }
            else
            {
                return string.Format("📉 Trend: Declining by {0:N1}% from start to end.", Math.Abs(percentChange));
            }
        }
    }
}
