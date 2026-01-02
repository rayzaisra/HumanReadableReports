using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Core
{
    public interface IReportDefinition
    {
        string Title { get; }
        List<ColumnDefinition> Columns { get; }
        GroupingDefinition Grouping { get; }
        List<string> TotalColumns { get; }
        object RawData { get; }
    }
}
