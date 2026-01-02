using HumanReadableReports.Core.Definition;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Examples.Examples
{
    public class Example4_ListDictionary
    {
        public byte[] GenerateFromDictionary()
        {
            // Common when working with NoSQL, APIs, or dynamic data
            var data = new List<Dictionary<string, object>>
        {
            new Dictionary<string, object>
            {
                { "OrderDate", new DateTime(2024, 10, 15) },
                { "CustomerName", "PT Maju Jaya" },
                { "OrderAmount", 25000000m },
                { "Status", "Completed" }
            },
            new Dictionary<string, object>
            {
                { "OrderDate", new DateTime(2024, 10, 16) },
                { "CustomerName", "CV Berkah" },
                { "OrderAmount", 18000000m },
                { "Status", "Completed" }
            },
            new Dictionary<string, object>
            {
                { "OrderDate", new DateTime(2024, 10, 17) },
                { "CustomerName", "Toko ABC" },
                { "OrderAmount", 12500000m },
                { "Status", "Pending" }
            }
        };

            var report = Report
                .From(data)
                .WithTitle("Order Report")
                .Column("OrderDate", "Date").AsDate("dd/MM/yyyy")
                .Column("CustomerName", "Customer")
                .Column("OrderAmount", "Amount").AsCurrency("IDR")
                .Column("Status")
                .Total("OrderAmount");

            return report.ToExcel();
        }
    }
}
