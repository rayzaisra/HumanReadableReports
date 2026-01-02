using HumanReadableReports.Core.Core;
using HumanReadableReports.Core.Models;
using HumanReadableReports.Core.Processing;
using HumanReadableReports.Core.Rendering;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Definition
{
    public class Report
    {
        private ReportDefinition _definition;

        private Report()
        {
            _definition = new ReportDefinition();
        }

        public static Report From(DataTable data)
        {
            var report = new Report();
            report._definition.SetData(data);
            return report;
        }

        public static Report From(List<Dictionary<string, object>> data)
        {
            var report = new Report();
            report._definition.SetData(data);
            return report;
        }

        public Report AutoDetectColumns()
        {
            if (_definition.RawData == null)
                throw new InvalidOperationException("Data source must be set before auto-detecting columns.");

            if (_definition.RawData is DataTable)
            {
                var dt = (DataTable)_definition.RawData;
                foreach (DataColumn col in dt.Columns)
                {
                    var columnDef = new ColumnDefinition(col.ColumnName);

                    // Auto-detect type based on DataColumn type
                    if (col.DataType == typeof(DateTime))
                        columnDef.Type = ColumnType.Date;
                    else if (col.DataType == typeof(decimal) || col.DataType == typeof(double) || col.DataType == typeof(float))
                        columnDef.Type = ColumnType.Number;
                    else if (col.DataType == typeof(int) || col.DataType == typeof(long))
                        columnDef.Type = ColumnType.Number;

                    _definition.AddColumn(columnDef);
                }
            }
            else if (_definition.RawData is List<Dictionary<string, object>>)
            {
                var list = (List<Dictionary<string, object>>)_definition.RawData;
                if (list.Count > 0)
                {
                    var firstRow = list[0];
                    foreach (var key in firstRow.Keys)
                    {
                        var columnDef = new ColumnDefinition(key);

                        // Try to detect type from first non-null value
                        var value = firstRow[key];
                        if (value != null && value != DBNull.Value)
                        {
                            if (value is DateTime)
                                columnDef.Type = ColumnType.Date;
                            else if (value is decimal || value is double || value is float || value is int || value is long)
                                columnDef.Type = ColumnType.Number;
                        }

                        _definition.AddColumn(columnDef);
                    }
                }
            }

            return this;
        }

        public Report WithTitle(string title)
        {
            _definition.Title = title;
            return this;
        }

        public Report Column(string name)
        {
            var column = new ColumnDefinition(name);
            _definition.AddColumn(column);
            return this;
        }

        public Report Column(string name, string displayName)
        {
            var column = new ColumnDefinition(name)
            {
                DisplayName = displayName
            };
            _definition.AddColumn(column);
            return this;
        }

        public Report Columns(params string[] columnNames)
        {
            foreach (var colName in columnNames)
            {
                var columnDef = new ColumnDefinition(colName);
                _definition.AddColumn(columnDef);
            }
            return this;
        }

        public Report AsDate(string format = "dd/MM/yyyy")
        {
            var lastColumn = GetLastColumn();
            lastColumn.Type = ColumnType.Date;
            lastColumn.Format = format;
            return this;
        }

        public Report AsCurrency(string currencyCode)
        {
            var lastColumn = GetLastColumn();
            lastColumn.Type = ColumnType.Currency;
            lastColumn.CurrencyCode = currencyCode;
            return this;
        }

        public Report AsNumber()
        {
            var lastColumn = GetLastColumn();
            lastColumn.Type = ColumnType.Number;
            return this;
        }

        public Report AsPercentage()
        {
            var lastColumn = GetLastColumn();
            lastColumn.Type = ColumnType.Percentage;
            return this;
        }

        public Report GroupBy(string columnName, GroupingType groupingType)
        {
            _definition.SetGrouping(columnName, groupingType);
            return this;
        }

        public Report Total(string columnName)
        {
            _definition.AddTotal(columnName);
            return this;
        }

        public byte[] ToExcel()
        {
            // Auto-detect columns if none defined
            if (_definition.Columns.Count == 0)
            {
                AutoDetectColumns();
            }

            var processor = new ReportProcessor();
            var processed = processor.Process(_definition);
            var renderer = new ExcelRenderer();
            return renderer.Render(processed);
        }
        public byte[] ToHtml()
        {
            // Auto-detect columns if none defined
            if (_definition.Columns.Count == 0)
            {
                AutoDetectColumns();
            }

            var processor = new ReportProcessor();
            var processed = processor.Process(_definition);
            var renderer = new HtmlRenderer();
            return renderer.Render(processed);
        }

        public byte[] ToCsv()
        {
            // Auto-detect columns if none defined
            if (_definition.Columns.Count == 0)
            {
                AutoDetectColumns();
            }

            var processor = new ReportProcessor();
            var processed = processor.Process(_definition);
            var renderer = new CsvRenderer();
            return renderer.Render(processed);
        }

        public string ExplainLikeImFive()
        {
            var processor = new ReportProcessor();
            var processed = processor.Process(_definition);
            var explainer = new Explanation.ReportExplainer();
            return explainer.Explain(processed);
        }

        private ColumnDefinition GetLastColumn()
        {
            if (_definition.Columns.Count == 0)
                throw new InvalidOperationException("No columns defined. Call Column() first.");
            return _definition.Columns[_definition.Columns.Count - 1];
        }

        public ReportDefinition GetDefinition()
        {
            return _definition;
        }
    }
}
