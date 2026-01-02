using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HumanReadableReports.Core.Models
{
    public class ColumnDefinition
    {
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public ColumnType Type { get; set; }
        public string Format { get; set; }
        public string CurrencyCode { get; set; }

        public ColumnDefinition(string name)
        {
            Name = name;
            DisplayName = name;
            Type = ColumnType.Text;
        }

        public object FormatValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return string.Empty;

            switch (Type)
            {
                case ColumnType.Date:
                    if (value is DateTime)
                        return ((DateTime)value).ToString(Format ?? "dd/MM/yyyy");
                    break;

                case ColumnType.Currency:
                    return FormatCurrency(value);

                case ColumnType.Number:
                    if (IsNumeric(value))
                        return FormatNumber(value);
                    break;

                case ColumnType.Percentage:
                    if (IsNumeric(value))
                        return string.Format("{0:N2}%", Convert.ToDecimal(value));
                    break;
            }

            return value.ToString();
        }

        private string FormatCurrency(object value)
        {
            if (!IsNumeric(value))
                return value.ToString();

            decimal amount = Convert.ToDecimal(value);
            string formatted = string.Format("{0:N2}", Math.Abs(amount));

            switch (CurrencyCode?.ToUpper())
            {
                case "IDR":
                    return string.Format("Rp {0}", formatted).Replace(",", ".");
                case "USD":
                    return string.Format("${0}", formatted);
                case "EUR":
                    return string.Format("€{0}", formatted);
                case "GBP":
                    return string.Format("£{0}", formatted);
                default:
                    return string.Format("{0} {1}", CurrencyCode, formatted);
            }
        }

        private string FormatNumber(object value)
        {
            decimal number = Convert.ToDecimal(value);
            return string.Format("{0:N2}", number);
        }

        private bool IsNumeric(object value)
        {
            return value is sbyte || value is byte || value is short || value is ushort ||
                   value is int || value is uint || value is long || value is ulong ||
                   value is float || value is double || value is decimal;
        }
    }

    public enum ColumnType
    {
        Text,
        Date,
        Currency,
        Number,
        Percentage
    }
}
