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
    public class FinancialReportController : Controller
    {
        public ActionResult DownloadReport(DateTime startDate, DateTime endDate, string format)
        {
            // Get data
            var data = GetFinancialData(startDate, endDate);

            // Build report
            var report = Report
                .From(data)
                .WithTitle($"Financial Report {startDate:MMM yyyy} - {endDate:MMM yyyy}")
                .Column("TransactionDate", "Date").AsDate("dd MMM yyyy")
                .Column("Description")
                .Column("Debit").AsCurrency("IDR")
                .Column("Credit").AsCurrency("IDR")
                .Column("Balance").AsCurrency("IDR")
                .GroupBy("TransactionDate", GroupingType.Month)
                .Total("Debit")
                .Total("Credit");

            // Render based on format
            byte[] fileContent;
            string contentType;
            string fileName;

            switch (format.ToLower())
            {
                case "html":
                    fileContent = report.ToHtml();
                    contentType = "text/html";
                    fileName = "FinancialReport.html";
                    break;
                case "csv":
                    fileContent = report.ToCsv();
                    contentType = "text/csv";
                    fileName = "FinancialReport.csv";
                    break;
                default:
                    fileContent = report.ToExcel();
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileName = "FinancialReport.xlsx";
                    break;
            }

            return File(fileContent, contentType, fileName);
        }

        private DataTable GetFinancialData(DateTime start, DateTime end)
        {
            // Your database logic here
            return new DataTable();
        }
    }
}