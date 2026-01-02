using HumanReadableReports.Core.Definition;
using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Examples.Examples
{
    public class Example3_MultipleCurrencies
    {
        public byte[] GenerateInternationalReport()
        {
            var data = GetInternationalSalesData();

            var report = Report
                .From(data)
                .WithTitle("International Sales Report")
                .Column("Region")
                .Column("Country")
                .Column("LocalAmount").AsCurrency("IDR")
                .Column("USDAmount").AsCurrency("USD")
                .Column("EURAmount").AsCurrency("EUR")
                .GroupBy("Region", GroupingType.Value)
                .Total("LocalAmount")
                .Total("USDAmount")
                .Total("EURAmount");

            return report.ToExcel();
        }

        private DataTable GetInternationalSalesData()
        {
            var dt = new DataTable();
            dt.Columns.Add("Region", typeof(string));
            dt.Columns.Add("Country", typeof(string));
            dt.Columns.Add("LocalAmount", typeof(decimal));
            dt.Columns.Add("USDAmount", typeof(decimal));
            dt.Columns.Add("EURAmount", typeof(decimal));

            dt.Rows.Add("Asia", "Indonesia", 15000000m, 1000m, 900m);
            dt.Rows.Add("Asia", "Singapore", 8000000m, 6000m, 5500m);
            dt.Rows.Add("Europe", "Germany", 5000000m, 3500m, 3000m);

            return dt;
        }
    }
}
