using HumanReadableReports.Core.Core;
using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Rendering
{
    public class HtmlRenderer : IReportRenderer
    {
        public byte[] Render(ProcessedReport report)
        {
            var html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='utf-8'>");
            html.AppendLine("<title>" + report.Title + "</title>");
            html.AppendLine("<style>");
            html.AppendLine(GetStyles());
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");

            html.AppendLine("<div class='container'>");
            html.AppendLine("<h1>" + report.Title + "</h1>");
            html.AppendLine("<p class='metadata'>Generated: " + report.GeneratedAt.ToString("dd MMM yyyy HH:mm") + "</p>");

            html.AppendLine("<table>");

            // Headers
            html.AppendLine("<thead><tr>");
            foreach (var col in report.Columns)
            {
                html.AppendLine("<th>" + col.DisplayName + "</th>");
            }
            html.AppendLine("</tr></thead>");

            // Body
            html.AppendLine("<tbody>");

            bool isAlternate = false;
            foreach (var group in report.Groups)
            {
                // Group header
                if (report.Groups.Count > 1)
                {
                    html.AppendLine("<tr class='group-header'>");
                    html.AppendLine("<td colspan='" + report.Columns.Count + "'>" + group.GroupName + "</td>");
                    html.AppendLine("</tr>");
                }

                // Rows
                foreach (var row in group.Rows)
                {
                    string rowClass = isAlternate ? "alternate" : "";
                    html.AppendLine("<tr class='" + rowClass + "'>");

                    foreach (var col in report.Columns)
                    {
                        var value = row[col.Name];
                        var formatted = col.FormatValue(value);
                        string align = IsNumericColumn(col) ? "right" : "left";
                        html.AppendLine("<td style='text-align:" + align + "'>" + formatted + "</td>");
                    }

                    html.AppendLine("</tr>");
                    isAlternate = !isAlternate;
                }

                // Subtotals
                if (group.Subtotals.Count > 0)
                {
                    html.AppendLine("<tr class='subtotal'>");
                    html.AppendLine("<td>Subtotal:</td>");

                    for (int i = 1; i < report.Columns.Count; i++)
                    {
                        var col = report.Columns[i];
                        if (group.Subtotals.ContainsKey(col.Name))
                        {
                            var value = group.Subtotals[col.Name];
                            var formatted = col.FormatValue(value);
                            html.AppendLine("<td style='text-align:right'>" + formatted + "</td>");
                        }
                        else
                        {
                            html.AppendLine("<td></td>");
                        }
                    }

                    html.AppendLine("</tr>");
                }
            }

            html.AppendLine("</tbody>");

            // Grand totals
            if (report.GrandTotals.Count > 0)
            {
                html.AppendLine("<tfoot>");
                html.AppendLine("<tr class='grand-total'>");
                html.AppendLine("<td>Grand Total:</td>");

                for (int i = 1; i < report.Columns.Count; i++)
                {
                    var col = report.Columns[i];
                    if (report.GrandTotals.ContainsKey(col.Name))
                    {
                        var value = report.GrandTotals[col.Name];
                        var formatted = col.FormatValue(value);
                        html.AppendLine("<td style='text-align:right'>" + formatted + "</td>");
                    }
                    else
                    {
                        html.AppendLine("<td></td>");
                    }
                }

                html.AppendLine("</tr>");
                html.AppendLine("</tfoot>");
            }

            html.AppendLine("</table>");
            html.AppendLine("</div>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            return Encoding.UTF8.GetBytes(html.ToString());
        }

        private string GetStyles()
        {
            return @"
                body { font-family: Arial, sans-serif; margin: 20px; background: #f5f5f5; }
                .container { max-width: 1200px; margin: 0 auto; background: white; padding: 30px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
                h1 { color: #333; margin-bottom: 10px; }
                .metadata { color: #666; font-size: 14px; margin-bottom: 20px; }
                table { width: 100%; border-collapse: collapse; margin-top: 20px; }
                th { background: #4472C4; color: white; padding: 12px; text-align: left; font-weight: bold; border: 1px solid #ddd; }
                td { padding: 10px; border: 1px solid #ddd; }
                tr.alternate { background: #fcfcfc; }
                tr.group-header { background: #D9E1F2; font-weight: bold; }
                tr.group-header td { padding: 8px 12px; }
                tr.subtotal { background: #f2f2f2; font-weight: bold; }
                tr.grand-total { background: #4472C4; color: white; font-weight: bold; font-size: 14px; }
                tbody tr:hover { background: #e8f4f8; }
            ";
        }

        private bool IsNumericColumn(ColumnDefinition col)
        {
            return col.Type == ColumnType.Currency ||
                   col.Type == ColumnType.Number ||
                   col.Type == ColumnType.Percentage;
        }

        public string GetContentType()
        {
            return "text/html";
        }

        public string GetFileExtension()
        {
            return ".html";
        }
    }
}
