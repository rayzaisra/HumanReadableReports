using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Models
{
    public class ProcessedReport
    {
        public string Title { get; set; }
        public List<ColumnDefinition> Columns { get; set; }
        public List<ReportGroup> Groups { get; set; }
        public Dictionary<string, decimal> GrandTotals { get; set; }
        public DateTime GeneratedAt { get; set; }
        public int TotalRowCount { get; set; }

        public ProcessedReport()
        {
            Columns = new List<ColumnDefinition>();
            Groups = new List<ReportGroup>();
            GrandTotals = new Dictionary<string, decimal>();
            GeneratedAt = DateTime.Now;
        }
    }

    public class ReportGroup
    {
        public string GroupName { get; set; }
        public List<ReportRow> Rows { get; set; }
        public Dictionary<string, decimal> Subtotals { get; set; }

        public ReportGroup()
        {
            Rows = new List<ReportRow>();
            Subtotals = new Dictionary<string, decimal>();
        }
    }

    public class ReportRow
    {
        public Dictionary<string, object> Values { get; set; }

        public ReportRow()
        {
            Values = new Dictionary<string, object>();
        }

        public object this[string columnName]
        {
            get { return Values.ContainsKey(columnName) ? Values[columnName] : null; }
            set { Values[columnName] = value; }
        }
    }
}
