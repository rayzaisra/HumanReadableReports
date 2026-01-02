using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Processing
{
    public class GroupingEngine
    {
        public List<ReportGroup> GroupRows(List<ReportRow> rows, GroupingDefinition grouping, List<ColumnDefinition> columns)
        {
            var groups = new List<ReportGroup>();
            var columnDef = columns.FirstOrDefault(c => c.Name == grouping.ColumnName);

            if (columnDef == null)
                return new List<ReportGroup> { new ReportGroup { GroupName = "Ungrouped", Rows = rows } };

            var grouped = rows.GroupBy(row => GetGroupKey(row[grouping.ColumnName], grouping.Type))
                              .OrderBy(g => g.Key);

            foreach (var grp in grouped)
            {
                var reportGroup = new ReportGroup
                {
                    GroupName = grp.Key,
                    Rows = grp.ToList()
                };
                groups.Add(reportGroup);
            }

            return groups;
        }

        private string GetGroupKey(object value, GroupingType type)
        {
            if (value == null || value == DBNull.Value)
                return "(Empty)";

            if (type == GroupingType.Value)
                return value.ToString();

            if (value is DateTime)
            {
                DateTime date = (DateTime)value;
                switch (type)
                {
                    case GroupingType.Day:
                        return date.ToString("dd MMM yyyy");
                    case GroupingType.Month:
                        return date.ToString("MMMM yyyy");
                    case GroupingType.Year:
                        return date.ToString("yyyy");
                }
            }

            return value.ToString();
        }
    }
}
