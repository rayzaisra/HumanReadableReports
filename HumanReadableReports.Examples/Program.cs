using HumanReadableReports.Examples.Examples;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Examples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("  HumanReadableReports - Usage Examples");
            Console.WriteLine("===========================================");
            Console.WriteLine();

            // Menu
            Console.WriteLine("Choose an example to run:");
            Console.WriteLine("1. Basic Report from DataTable");
            Console.WriteLine("2. Grouped Report with Subtotals");
            Console.WriteLine("3. Multiple Currencies");
            Console.WriteLine("4. Using List<Dictionary>");
            Console.WriteLine("5. All Output Formats");
            Console.WriteLine("6. Explain Like I'm Five");
            Console.WriteLine("7. Advanced Grouping");
            Console.WriteLine("8. Percentage Columns");
            Console.WriteLine("0. Run All Examples");
            Console.WriteLine();
            Console.Write("Enter choice: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        RunExample1();
                        break;
                    case "2":
                        RunExample2();
                        break;
                    case "3":
                        RunExample3();
                        break;
                    case "4":
                        RunExample4();
                        break;
                    case "5":
                        RunExample5();
                        break;
                    case "6":
                        RunExample6();
                        break;
                    case "7":
                        RunExample7();
                        break;
                    case "8":
                        RunExample8();
                        break;
                    case "0":
                        RunAllExamples();
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("ERROR: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static void RunExample1()
        {
            Console.WriteLine("\n--- Example 1: Basic Report ---\n");
            var example = new Example1_BasicReport();
            var report = example.GenerateBasicReport();
            System.IO.File.WriteAllBytes("Example1_BasicReport.xlsx", report);
            Console.WriteLine("✓ Generated: Example1_BasicReport.xlsx");
        }

        static void RunExample2()
        {
            Console.WriteLine("\n--- Example 2: Grouped Report ---\n");
            var example = new Example2_GroupedReport();
            var data = CreateSampleData();
            var report = example.GenerateMonthlyReport(data);
            System.IO.File.WriteAllBytes("Example2_GroupedReport.xlsx", report);
            Console.WriteLine("✓ Generated: Example2_GroupedReport.xlsx");
        }

        static void RunExample3()
        {
            Console.WriteLine("\n--- Example 3: Multiple Currencies ---\n");
            var example = new Example3_MultipleCurrencies();
            var report = example.GenerateInternationalReport();
            System.IO.File.WriteAllBytes("Example3_Currencies.xlsx", report);
            Console.WriteLine("✓ Generated: Example3_Currencies.xlsx");
        }

        static void RunExample4()
        {
            Console.WriteLine("\n--- Example 4: List<Dictionary> ---\n");
            var example = new Example4_ListDictionary();
            var report = example.GenerateFromDictionary();
            System.IO.File.WriteAllBytes("Example4_Dictionary.xlsx", report);
            Console.WriteLine("✓ Generated: Example4_Dictionary.xlsx");
        }

        static void RunExample5()
        {
            Console.WriteLine("\n--- Example 5: Multiple Formats ---\n");
            var example = new Example5_MultipleFormats();
            var data = CreateSampleData();
            example.GenerateAllFormats(data);
            Console.WriteLine("✓ Generated: report.xlsx, report.html, report.csv");
        }

        static void RunExample6()
        {
            Console.WriteLine("\n--- Example 6: Explain Feature ---\n");
            var example = new Example6_ExplainFeature();
            var data = CreateSampleData();
            example.GenerateWithExplanation(data);
            Console.WriteLine("✓ Generated: revenue_report.xlsx");
            Console.WriteLine("✓ See console output for explanation");
        }

        static void RunExample7()
        {
            Console.WriteLine("\n--- Example 7: Advanced Grouping ---\n");
            var example = new Example7_AdvancedGrouping();
            var data = CreateSampleData();
            example.YearlyGrouping(data);
            example.CategoryGrouping(data);
            Console.WriteLine("✓ Generated: yearly_summary.xlsx, category_report.xlsx");
        }

        static void RunExample8()
        {
            Console.WriteLine("\n--- Example 8: Percentage Columns ---\n");
            var example = new Example8_PercentageColumns();
            var data = CreatePerformanceData();
            var report = example.GeneratePerformanceReport(data);
            System.IO.File.WriteAllBytes("Example8_Performance.xlsx", report);
            Console.WriteLine("✓ Generated: Example8_Performance.xlsx");
        }

        static void RunAllExamples()
        {
            RunExample1();
            RunExample2();
            RunExample3();
            RunExample4();
            RunExample5();
            RunExample6();
            RunExample7();
            RunExample8();
            Console.WriteLine("\n✓ All examples completed!");
        }

        static System.Data.DataTable CreateSampleData()
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("Date", typeof(DateTime));
            dt.Columns.Add("Product", typeof(string));
            dt.Columns.Add("Amount", typeof(decimal));

            dt.Rows.Add(new DateTime(2024, 1, 15), "Laptop", 15000000m);
            dt.Rows.Add(new DateTime(2024, 2, 20), "Mouse", 500000m);
            dt.Rows.Add(new DateTime(2024, 3, 10), "Keyboard", 1200000m);

            return dt;
        }

        static System.Data.DataTable CreatePerformanceData()
        {
            var dt = new System.Data.DataTable();
            dt.Columns.Add("Salesperson", typeof(string));
            dt.Columns.Add("TargetAmount", typeof(decimal));
            dt.Columns.Add("ActualAmount", typeof(decimal));
            dt.Columns.Add("Achievement", typeof(decimal));

            dt.Rows.Add("John Doe", 100000000m, 120000000m, 1.20m);
            dt.Rows.Add("Jane Smith", 150000000m, 145000000m, 0.97m);

            return dt;
        }
    }
}
