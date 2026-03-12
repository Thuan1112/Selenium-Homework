using System.Globalization;


namespace Jira010_Practice.Utils
{
    public class DateFormatUtils
    {
        public static DateTime ParseDate(string dateInput)
        {
            if (DateTime.TryParseExact(dateInput, "dd-MMM-yyyy",
                                                  CultureInfo.InvariantCulture,
                                                  DateTimeStyles.None,
                                                  out DateTime parsedDate))
            {
                return parsedDate;
            }

            throw new FormatException($" Invalid date format: '{dateInput}'. Expected format is 'dd-MMM-yyyy' (e.g. 11-Dec-2020).");
        }

        public static (int Start, int End) ParseYearRange(string rangeLabel)
        {
            var parts = rangeLabel.Split('-');

            if (parts.Length != 2 ||
                !int.TryParse(parts[0].Trim(), out int startYear) ||
                !int.TryParse(parts[1].Trim(), out int endYear))
            {
                throw new FormatException($" Invalid year range label: '{rangeLabel}'. Expected format: 'YYYY - YYYY'");
            }

            return (startYear, endYear);
        }
    }
}