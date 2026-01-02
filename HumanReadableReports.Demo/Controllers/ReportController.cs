using HumanReadableReports.Core.Definition;
using HumanReadableReports.Core.Models;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HumanReadableReports.Demo.Controllers
{
    public class ReportController : Controller
    {
        // GET: Report
        public ActionResult Index()
        {
            return View();
        }

        // GET: Report/SalesReport
        public ActionResult SalesReport(string format = "excel")
        {
            // Simulate data from stored procedure or database query
            var data = GetSampleSalesData();

            // Build report using fluent API
            var report = Report
                .From(data)
                .WithTitle("Monthly Sales Report - 2024")
                .Column("TransactionDate", "Date").AsDate("dd MMM yyyy")
                .Column("Product", "Product Name")
                .Column("Category")
                .Column("Quantity").AsNumber()
                .Column("Amount").AsCurrency("IDR")
                .GroupBy("TransactionDate", GroupingType.Month)
                .Total("Quantity")
                .Total("Amount");

            // Get explanation
            var explanation = report.ExplainLikeImFive();
            ViewBag.Explanation = explanation;

            // Render to requested format
            byte[] fileContent;
            string contentType;
            string fileName;

            switch (format.ToLower())
            {
                case "html":
                    fileContent = report.ToHtml();
                    contentType = "text/html";
                    fileName = "SalesReport.html";
                    break;

                case "csv":
                    fileContent = report.ToCsv();
                    contentType = "text/csv";
                    fileName = "SalesReport.csv";
                    break;

                default: // excel
                    fileContent = report.ToExcel();
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileName = "SalesReport.xlsx";
                    break;
            }

            return File(fileContent, contentType, fileName);
        }

        // GET: Report/TransactionReport
        public ActionResult TransactionReport(string format = "excel")
        {
            // Example using List<Dictionary<string, object>>
            var data = GetSampleTransactionData();

            var report = Report
                .From(data)
                .WithTitle("Daily Transaction Report")
                .Column("Date").AsDate("dd/MM/yyyy")
                .Column("Customer")
                .Column("TransactionType", "Type")
                .Column("Amount").AsCurrency("USD")
                .GroupBy("Date", GroupingType.Day)
                .Total("Amount");

            byte[] fileContent;
            string contentType;
            string fileName;

            switch (format.ToLower())
            {
                case "html":
                    fileContent = report.ToHtml();
                    contentType = "text/html";
                    fileName = "TransactionReport.html";
                    break;

                case "csv":
                    fileContent = report.ToCsv();
                    contentType = "text/csv";
                    fileName = "TransactionReport.csv";
                    break;

                default:
                    fileContent = report.ToExcel();
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileName = "TransactionReport.xlsx";
                    break;
            }

            return File(fileContent, contentType, fileName);
        }

        #region Mock Data Methods

        private DataTable GetSampleSalesData()
        {
            var dt = new DataTable();
            dt.Columns.Add("TransactionDate", typeof(DateTime));
            dt.Columns.Add("Product", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("Amount", typeof(decimal));

            // January 2024
            dt.Rows.Add(new DateTime(2024, 1, 15), "Laptop Dell XPS", "Electronics", 5, 75000000);
            dt.Rows.Add(new DateTime(2024, 1, 20), "Mouse Logitech", "Accessories", 20, 2000000);
            dt.Rows.Add(new DateTime(2024, 1, 25), "Keyboard Mechanical", "Accessories", 15, 6000000);

            // February 2024
            dt.Rows.Add(new DateTime(2024, 2, 5), "Monitor LG 27\"", "Electronics", 8, 32000000);
            dt.Rows.Add(new DateTime(2024, 2, 12), "Laptop HP Pavilion", "Electronics", 3, 42000000);
            dt.Rows.Add(new DateTime(2024, 2, 18), "Webcam HD", "Accessories", 12, 4800000);

            // March 2024
            dt.Rows.Add(new DateTime(2024, 3, 8), "Laptop MacBook Pro", "Electronics", 2, 60000000);
            dt.Rows.Add(new DateTime(2024, 3, 15), "USB Hub", "Accessories", 25, 3750000);
            dt.Rows.Add(new DateTime(2024, 3, 22), "Headset Gaming", "Accessories", 10, 5000000);
            dt.Rows.Add(new DateTime(2024, 3, 28), "Monitor Samsung 32\"", "Electronics", 6, 36000000);

            return dt;
        }

        private List<Dictionary<string, object>> GetSampleTransactionData()
        {
            var data = new List<Dictionary<string, object>>();

            data.Add(new Dictionary<string, object>
            {
                { "Date", new DateTime(2024, 10, 1) },
                { "Customer", "PT Maju Jaya" },
                { "TransactionType", "Payment" },
                { "Amount", 15000m }
            });

            data.Add(new Dictionary<string, object>
            {
                { "Date", new DateTime(2024, 10, 1) },
                { "Customer", "CV Berkah Sejahtera" },
                { "TransactionType", "Payment" },
                { "Amount", 8500m }
            });

            data.Add(new Dictionary<string, object>
            {
                { "Date", new DateTime(2024, 10, 2) },
                { "Customer", "PT Global Tech" },
                { "TransactionType", "Refund" },
                { "Amount", -2000m }
            });

            data.Add(new Dictionary<string, object>
            {
                { "Date", new DateTime(2024, 10, 2) },
                { "Customer", "Toko Elektronik ABC" },
                { "TransactionType", "Payment" },
                { "Amount", 12000m }
            });

            data.Add(new Dictionary<string, object>
            {
                { "Date", new DateTime(2024, 10, 3) },
                { "Customer", "PT Cahaya Abadi" },
                { "TransactionType", "Payment" },
                { "Amount", 25000m }
            });

            return data;
        }

        #endregion
    }
}