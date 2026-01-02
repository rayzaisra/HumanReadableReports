using HumanReadableReports.Core.Core;
using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Definition
{
    public class ReportDefinition : IReportDefinition
    {
        public string Title { get; set; }
        public List<ColumnDefinition> Columns { get; private set; }
        public GroupingDefinition Grouping { get; private set; }
        public List<string> TotalColumns { get; private set; }
        public object RawData { get; private set; }

        public ReportDefinition()
        {
            Columns = new List<ColumnDefinition>();
            Grouping = new GroupingDefinition();
            TotalColumns = new List<string>();
            Title = "Report";
        }

        public void SetData(object data)
        {
            RawData = data;
        }

        public void AddColumn(ColumnDefinition column)
        {
            Columns.Add(column);
        }

        public void SetGrouping(string columnName, GroupingType type)
        {
            Grouping = new GroupingDefinition
            {
                ColumnName = columnName,
                Type = type
            };
        }

        public void AddTotal(string columnName)
        {
            if (!TotalColumns.Contains(columnName))
            {
                TotalColumns.Add(columnName);
            }
        }
    }
}
