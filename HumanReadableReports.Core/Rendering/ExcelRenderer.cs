using HumanReadableReports.Core.Core;
using HumanReadableReports.Core.Models;

using OfficeOpenXml;
using OfficeOpenXml.Style;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Rendering
{
    public class ExcelRenderer : IReportRenderer
    {
        private const int HEADER_ROW = 1;
        private readonly Color HeaderColor = Color.FromArgb(68, 114, 196);
        private readonly Color GroupHeaderColor = Color.FromArgb(217, 225, 242);
        private readonly Color SubtotalColor = Color.FromArgb(242, 242, 242);
        private readonly Color AlternateRowColor = Color.FromArgb(252, 252, 252);

        public byte[] Render(ProcessedReport report)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(report.Title);
                int currentRow = HEADER_ROW;

                // Title
                worksheet.Cells[currentRow, 1].Value = report.Title;
                worksheet.Cells[currentRow, 1, currentRow, report.Columns.Count].Merge = true;
                StyleTitle(worksheet.Cells[currentRow, 1, currentRow, report.Columns.Count]);
                currentRow += 2;

                // Headers
                int headerRow = currentRow;
                for (int i = 0; i < report.Columns.Count; i++)
                {
                    worksheet.Cells[currentRow, i + 1].Value = report.Columns[i].DisplayName;
                }
                StyleHeaders(worksheet.Cells[currentRow, 1, currentRow, report.Columns.Count]);
                worksheet.View.FreezePanes(currentRow + 1, 1);
                currentRow++;

                // Data Groups
                bool isAlternateRow = false;
                foreach (var group in report.Groups)
                {
                    // Group Header (if multiple groups)
                    if (report.Groups.Count > 1)
                    {
                        worksheet.Cells[currentRow, 1].Value = group.GroupName;
                        worksheet.Cells[currentRow, 1, currentRow, report.Columns.Count].Merge = true;
                        StyleGroupHeader(worksheet.Cells[currentRow, 1, currentRow, report.Columns.Count]);
                        currentRow++;
                    }

                    // Group Rows
                    foreach (var row in group.Rows)
                    {
                        for (int i = 0; i < report.Columns.Count; i++)
                        {
                            var column = report.Columns[i];
                            var value = row[column.Name];
                            WriteCell(worksheet, currentRow, i + 1, value, column);
                        }

                        if (isAlternateRow)
                        {
                            StyleAlternateRow(worksheet.Cells[currentRow, 1, currentRow, report.Columns.Count]);
                        }

                        isAlternateRow = !isAlternateRow;
                        currentRow++;
                    }

                    // Subtotals
                    if (group.Subtotals.Count > 0)
                    {
                        worksheet.Cells[currentRow, 1].Value = "Subtotal:";
                        for (int i = 0; i < report.Columns.Count; i++)
                        {
                            var column = report.Columns[i];
                            if (group.Subtotals.ContainsKey(column.Name))
                            {
                                var value = group.Subtotals[column.Name];
                                WriteCell(worksheet, currentRow, i + 1, value, column);
                            }
                        }
                        StyleSubtotal(worksheet.Cells[currentRow, 1, currentRow, report.Columns.Count]);
                        currentRow++;
                    }
                }

                // Grand Totals
                if (report.GrandTotals.Count > 0)
                {
                    currentRow++;
                    worksheet.Cells[currentRow, 1].Value = "Grand Total:";
                    for (int i = 0; i < report.Columns.Count; i++)
                    {
                        var column = report.Columns[i];
                        if (report.GrandTotals.ContainsKey(column.Name))
                        {
                            var value = report.GrandTotals[column.Name];
                            WriteCell(worksheet, currentRow, i + 1, value, column);
                        }
                    }
                    StyleGrandTotal(worksheet.Cells[currentRow, 1, currentRow, report.Columns.Count]);
                }

                // Auto-fit columns
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Borders
                ApplyBorders(worksheet, headerRow, currentRow, report.Columns.Count);

                return package.GetAsByteArray();
            }
        }

        private void WriteCell(ExcelWorksheet ws, int row, int col, object value, ColumnDefinition column)
        {
            if (value == null || value == DBNull.Value)
            {
                ws.Cells[row, col].Value = string.Empty;
                return;
            }

            switch (column.Type)
            {
                case ColumnType.Date:
                    if (value is DateTime)
                    {
                        ws.Cells[row, col].Value = (DateTime)value;
                        ws.Cells[row, col].Style.Numberformat.Format = column.Format ?? "dd/mm/yyyy";
                    }
                    else
                    {
                        ws.Cells[row, col].Value = value.ToString();
                    }
                    break;

                case ColumnType.Currency:
                case ColumnType.Number:
                    if (IsNumeric(value))
                    {
                        ws.Cells[row, col].Value = Convert.ToDecimal(value);
                        ws.Cells[row, col].Style.Numberformat.Format = "#,##0.00";
                    }
                    else
                    {
                        ws.Cells[row, col].Value = value.ToString();
                    }
                    break;

                case ColumnType.Percentage:
                    if (IsNumeric(value))
                    {
                        ws.Cells[row, col].Value = Convert.ToDecimal(value);
                        ws.Cells[row, col].Style.Numberformat.Format = "0.00%";
                    }
                    else
                    {
                        ws.Cells[row, col].Value = value.ToString();
                    }
                    break;

                default:
                    ws.Cells[row, col].Value = value.ToString();
                    break;
            }
        }

        private void StyleTitle(ExcelRange range)
        {
            range.Style.Font.Size = 16;
            range.Style.Font.Bold = true;
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
        }

        private void StyleHeaders(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.Color.SetColor(Color.White);
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(HeaderColor);
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        }

        private void StyleGroupHeader(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(GroupHeaderColor);
        }

        private void StyleSubtotal(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(SubtotalColor);
        }

        private void StyleGrandTotal(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.Size = 12;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(HeaderColor);
            range.Style.Font.Color.SetColor(Color.White);
        }

        private void StyleAlternateRow(ExcelRange range)
        {
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(AlternateRowColor);
        }

        private void ApplyBorders(ExcelWorksheet ws, int startRow, int endRow, int columnCount)
        {
            var range = ws.Cells[startRow, 1, endRow, columnCount];
            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        }

        private bool IsNumeric(object value)
        {
            return value is sbyte || value is byte || value is short || value is ushort ||
                   value is int || value is uint || value is long || value is ulong ||
                   value is float || value is double || value is decimal;
        }

        public string GetContentType()
        {
            return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        }

        public string GetFileExtension()
        {
            return ".xlsx";
        }
    }
}
