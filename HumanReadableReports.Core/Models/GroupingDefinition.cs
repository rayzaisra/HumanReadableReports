using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Models
{
    public class GroupingDefinition
    {
        public string ColumnName { get; set; }
        public GroupingType Type { get; set; }

        public GroupingDefinition()
        {
            Type = GroupingType.None;
        }
    }

    public enum GroupingType
    {
        None,
        Day,
        Month,
        Year,
        Value
    }
}
