using HumanReadableReports.Core.Core;
using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Processing
{
    public class ReportProcessor : IReportProcessor
    {
        public ProcessedReport Process(IReportDefinition definition)
        {
            var report = new ProcessedReport
            {
                Title = definition.Title,
                Columns = definition.Columns
            };

            var rows = ConvertToRows(definition.RawData, definition.Columns);
            report.TotalRowCount = rows.Count;

            if (definition.Grouping.Type == GroupingType.None)
            {
                var group = new ReportGroup { GroupName = "All Data" };
                group.Rows = rows;
                CalculateSubtotals(group, definition.TotalColumns);
                report.Groups.Add(group);
            }
            else
            {
                var grouper = new GroupingEngine();
                report.Groups = grouper.GroupRows(rows, definition.Grouping, definition.Columns);

                foreach (var group in report.Groups)
                {
                    CalculateSubtotals(group, definition.TotalColumns);
                }
            }

            CalculateGrandTotals(report, definition.TotalColumns);

            return report;
        }

        private List<ReportRow> ConvertToRows(object rawData, List<ColumnDefinition> columns)
        {
            var rows = new List<ReportRow>();

            if (rawData is DataTable)
            {
                rows = ConvertFromDataTable((DataTable)rawData, columns);
            }
            else if (rawData is List<Dictionary<string, object>>)
            {
                rows = ConvertFromDictionary((List<Dictionary<string, object>>)rawData, columns);
            }

            return rows;
        }

        private List<ReportRow> ConvertFromDataTable(DataTable dt, List<ColumnDefinition> columns)
        {
            var rows = new List<ReportRow>();
            var columnNames = columns.Select(c => c.Name).ToList();

            foreach (DataRow dr in dt.Rows)
            {
                var row = new ReportRow();
                foreach (var colName in columnNames)
                {
                    if (dt.Columns.Contains(colName))
                    {
                        row[colName] = dr[colName];
                    }
                }
                rows.Add(row);
            }

            return rows;
        }

        private List<ReportRow> ConvertFromDictionary(List<Dictionary<string, object>> data, List<ColumnDefinition> columns)
        {
            var rows = new List<ReportRow>();
            var columnNames = columns.Select(c => c.Name).ToList();

            foreach (var dict in data)
            {
                var row = new ReportRow();
                foreach (var colName in columnNames)
                {
                    if (dict.ContainsKey(colName))
                    {
                        row[colName] = dict[colName];
                    }
                }
                rows.Add(row);
            }

            return rows;
        }

        private void CalculateSubtotals(ReportGroup group, List<string> totalColumns)
        {
            foreach (var colName in totalColumns)
            {
                decimal total = 0;
                foreach (var row in group.Rows)
                {
                    var value = row[colName];
                    if (value != null && value != DBNull.Value && IsNumeric(value))
                    {
                        total += Convert.ToDecimal(value);
                    }
                }
                group.Subtotals[colName] = total;
            }
        }

        private void CalculateGrandTotals(ProcessedReport report, List<string> totalColumns)
        {
            foreach (var colName in totalColumns)
            {
                decimal grandTotal = 0;
                foreach (var group in report.Groups)
                {
                    if (group.Subtotals.ContainsKey(colName))
                    {
                        grandTotal += group.Subtotals[colName];
                    }
                }
                report.GrandTotals[colName] = grandTotal;
            }
        }

        private bool IsNumeric(object value)
        {
            return value is sbyte || value is byte || value is short || value is ushort ||
                   value is int || value is uint || value is long || value is ulong ||
                   value is float || value is double || value is decimal;
        }
    }
}
